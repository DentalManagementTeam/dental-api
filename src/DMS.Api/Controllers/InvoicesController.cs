using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class InvoicesController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public InvoicesController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<InvoiceDto>>>> GetInvoices(
        [FromQuery] string? patientId,
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var list = await _service.GetInvoicesAsync(patientId, branchId, status, ct);
        return Success(list);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<ApiResponse<PagedResult<InvoiceDto>>>> GetPagedInvoices(
        [FromQuery] string? patientId,
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedInvoicesAsync(patientId, branchId, status, page, pageSize, ct);
        return Success(result, "Invoices paged result retrieved successfully.");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceById(string id, CancellationToken ct)
    {
        var inv = await _service.GetInvoiceByIdAsync(id, ct);
        if (inv == null)
            return NotFoundResponse<InvoiceDto>($"Invoice '{id}' not found.");
        return Success(inv);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> CreateInvoice([FromBody] InvoiceDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var inv = await _service.CreateInvoiceAsync(dto, op, ct);
        return CreatedResponse(inv);
    }

    [HttpPost("{id}/finalize")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> FinalizeInvoice(
        string id,
        [FromBody] FinalizeInvoiceRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var inv = await _service.FinalizeInvoiceAsync(id, req, op, ct);
        if (inv == null)
            return NotFoundResponse<InvoiceDto>($"Invoice '{id}' not found.");
        return Success(inv, "Invoice finalized and locked successfully.");
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> CancelInvoice(
        string id,
        [FromBody] CancelInvoiceRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var inv = await _service.CancelInvoiceAsync(id, req, op, ct);
        if (inv == null)
            return NotFoundResponse<InvoiceDto>($"Invoice '{id}' not found.");
        return Success(inv, "Invoice cancelled and balance reversed successfully.");
    }

    [HttpPost("{id}/payment-plan")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> SetupPaymentPlan(
        string id,
        [FromBody] SetupPaymentPlanRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var inv = await _service.SetupPaymentPlanAsync(id, req, op, ct);
        if (inv == null)
            return NotFoundResponse<InvoiceDto>($"Invoice '{id}' not found.");
        return Success(inv, "Payment plan established successfully.");
    }
}

[Route("api/v1/[controller]")]
public class PaymentsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public PaymentsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PaymentDto>>>> GetPayments(
        [FromQuery] string? patientId,
        [FromQuery] string? invoiceId,
        CancellationToken ct)
    {
        var list = await _service.GetPaymentsAsync(patientId, invoiceId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> GetPaymentById(string id, CancellationToken ct)
    {
        var payment = await _service.GetPaymentByIdAsync(id, ct);
        if (payment == null)
            return NotFoundResponse<PaymentDto>($"Payment/Receipt '{id}' not found.");
        return Success(payment);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> RecordPayment(
        [FromBody] RecordPaymentRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var idempotencyHeader = Request.Headers["x-idempotency-key"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(req.IdempotencyKey) && !string.IsNullOrWhiteSpace(idempotencyHeader))
        {
            req.IdempotencyKey = idempotencyHeader;
        }

        var payment = await _service.RecordPaymentAsync(req, op, ct);
        return CreatedResponse(payment);
    }

    [HttpPost("refund")]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> ProcessRefund(
        [FromBody] ProcessRefundRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var refund = await _service.ProcessRefundAsync(req, op, ct);
        if (refund == null)
            return NotFoundResponse<PaymentDto>($"Original payment '{req.PaymentId}' not found.");
        return Success(refund, "Refund transaction processed successfully.");
    }

    [HttpPost("allocate-deposit")]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> AllocateDeposit(
        [FromBody] AllocateDepositRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var alloc = await _service.AllocateDepositAsync(req, op, ct);
        if (alloc == null)
            return NotFoundResponse<PaymentDto>($"Deposit '{req.DepositPaymentId}' not found.");
        return Success(alloc, "Deposit allocated across specified invoices.");
    }

    [HttpGet("patient-summary/{patientId}")]
    public async Task<ActionResult<ApiResponse<PatientBillingSummaryDto>>> GetPatientBillingSummary(
        string patientId,
        CancellationToken ct)
    {
        var summary = await _service.GetPatientBillingSummaryAsync(patientId, ct);
        return Success(summary);
    }
}

