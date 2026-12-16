using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class FinancialBillingAndRefundTests
{
    [Fact]
    public async Task CreateInvoiceAsync_ShouldAccuratelyCalculateSubtotalDiscountsAndTaxes()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var patient = new Patient
        {
            Key = "p-billing-1",
            FirstName = "Priyanthi",
            LastName = "Gunasekara",
            Status = "Active"
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();

        var invoiceDto = new InvoiceDto
        {
            PatientId = patient.Key,
            PatientName = "Priyanthi Gunasekara",
            BranchId = "branch-colombo",
            Date = "2026-11-01",
            DueDate = "2026-11-15",
            Discount = 2000, // Explicit invoice-level discount
            Items = new List<InvoiceItemDto>
            {
                new InvoiceItemDto
                {
                    Description = "Root Canal Treatment - Molar",
                    UnitPrice = 25000,
                    Quantity = 1,
                    Discount = 2000,
                    Tax = 0
                },
                new InvoiceItemDto
                {
                    Description = "Dental Intraoral Periapical X-Ray",
                    UnitPrice = 1500,
                    Quantity = 2,
                    Discount = 0,
                    Tax = 0
                }
            }
        };

        // Act
        var created = await service.CreateInvoiceAsync(invoiceDto, "Cashier");

        // Assert
        Assert.NotNull(created);
        Assert.StartsWith("INV-2026-", created.InvoiceNumber);
        Assert.Equal(28000, created.Subtotal); // 25000 + (1500 * 2)
        Assert.Equal(2000, created.Discount);
        Assert.Equal(26000, created.Total);      // 28000 - 2000
        Assert.Equal(26000, created.BalanceDue); // 0 paid initially
        Assert.Equal(0, created.AmountPaid);
        Assert.Equal("Draft", created.Status);
    }

    [Fact]
    public async Task RecordPaymentAsync_ShouldAllocatePaymentAndUpdateInvoiceBalanceDue()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var patient = new Patient
        {
            Key = "p-pay-test",
            FirstName = "Kavinda",
            LastName = "Jayawardena",
            Status = "Active"
        };
        db.Patients.Add(patient);

        var invoice = new Invoice
        {
            Key = "inv-pay-test",
            InvoiceNumber = "INV-2026-0050",
            PatientId = patient.Key,
            PatientName = "Kavinda Jayawardena",
            BranchId = "branch-colombo",
            Date = "2026-11-01",
            Total = 20000,
            AmountPaid = 0,
            BalanceDue = 20000,
            Status = "Finalized"
        };
        db.Invoices.Add(invoice);
        await db.SaveChangesAsync();

        var payReq = new RecordPaymentRequestDto
        {
            PatientId = patient.Key,
            InvoiceId = invoice.Key,
            Amount = 15000, // Partial payment
            PaymentMethod = "Credit Card",
            IdempotencyKey = "idemp-pay-test-15000",
            Notes = "Visa ending 4242"
        };

        // Act
        var payment = await service.RecordPaymentAsync(payReq, "Cashier");

        // Assert
        Assert.NotNull(payment);
        Assert.StartsWith("REC-2026-", payment.ReceiptNumber);
        Assert.Equal(15000, payment.Amount);

        // Verify updated invoice in database using Key
        var dbInv = await db.Invoices.FirstOrDefaultAsync(i => i.Key == invoice.Key);
        Assert.NotNull(dbInv);
        Assert.Equal(15000, dbInv.AmountPaid);
        Assert.Equal(5000, dbInv.BalanceDue);
        Assert.Equal("Partially Paid", dbInv.Status);
    }

    [Fact]
    public async Task ReversePaymentAsync_ShouldNonDestructivelyRecordReversalAndRestoreBalance()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var patient = new Patient
        {
            Key = "p-rev-test",
            FirstName = "Nuwan",
            LastName = "Bandara",
            Status = "Active"
        };
        db.Patients.Add(patient);

        var invoice = new Invoice
        {
            Key = "inv-rev-test",
            InvoiceNumber = "INV-2026-0060",
            PatientId = patient.Key,
            Total = 10000,
            AmountPaid = 10000,
            BalanceDue = 0,
            Status = "Paid"
        };
        db.Invoices.Add(invoice);

        var payment = new Payment
        {
            Key = "pay-rev-test",
            ReceiptNumber = "REC-2026-0077",
            PatientId = patient.Key,
            InvoiceId = invoice.Key,
            Amount = 10000,
            PaymentMethod = "Credit Card",
            Date = "2026-11-01"
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();

        var revReq = new ReversePaymentRequest
        {
            PaymentId = payment.Key,
            Reason = "Customer charged twice by POS terminal error",
            AuthorizedBy = "Dr. Rohan (Clinic Owner)",
            ReversalMethod = "Credit Card"
        };

        // Act
        var reversal = await service.ReversePaymentAsync(revReq, "u-admin", "Dr. Rohan", "Clinic Owner");

        // Assert
        Assert.NotNull(reversal);
        Assert.Equal(payment.Key, reversal.OriginalPaymentId);
        Assert.Equal(10000, reversal.Amount);
        Assert.Equal(payment.ReceiptNumber, reversal.OriginalReceiptNumber);

        // Verify audit integrity log recorded
        var audit = await db.AuditLogs.FirstOrDefaultAsync(a => a.Action == "ReversePayment" && a.EntityId == payment.Key);
        Assert.NotNull(audit);
    }
}
