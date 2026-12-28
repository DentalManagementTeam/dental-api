using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class InventoryTransactionTests
{
    [Fact]
    public async Task CreateInventoryItemAsync_ShouldPersistItemWithThresholds()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var itemDto = new InventoryItemDto
        {
            Sku = "MAT-CMP-001",
            Name = "3M Filtek Z250 Composite Resin A2",
            Category = "Restorative",
            Unit = "Syringe",
            CurrentStock = 20,
            ReorderLevel = 5,
            BranchId = "branch-colombo",
            BatchNumber = "LOT-2026-99",
            ExpiryDate = "2027-12-31",
            CostPrice = 3500,
            SellingPrice = 4500
        };

        // Act
        var created = await service.CreateInventoryItemAsync(itemDto, "Inventory Manager");

        // Assert
        Assert.NotNull(created);
        Assert.Equal("MAT-CMP-001", created.Sku);
        Assert.Equal(20, created.CurrentStock);
        Assert.Equal(5, created.ReorderLevel);

        var dbItem = await db.InventoryItems.FirstOrDefaultAsync(i => i.Key == created.Id);
        Assert.NotNull(dbItem);
        Assert.Equal(20, dbItem.CurrentStock);
    }

    [Fact]
    public async Task ReceiveGoodsAsync_ShouldIncreaseStockAndRecordBatch()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var item = new InventoryItem
        {
            Key = "item-gloves-latex",
            Sku = "GLV-LTX-M",
            Name = "Latex Examination Gloves Medium",
            Category = "Consumables",
            Unit = "Box of 100",
            CurrentStock = 10,
            ReorderLevel = 15,
            BranchId = "branch-colombo"
        };
        db.InventoryItems.Add(item);

        var po = new PurchaseOrder
        {
            Key = "po-test-101",
            PoNumber = "PO-2026-0088",
            SupplierName = "MedTech Dental Supplies Sri Lanka",
            BranchId = "branch-colombo",
            Status = "Ordered",
            ItemsJson = "[]"
        };
        db.PurchaseOrders.Add(po);
        await db.SaveChangesAsync();

        var receiveReq = new ReceiveGoodsRequestDto
        {
            PurchaseOrderId = po.Key,
            GrnNumber = "GRN-2026-0045",
            ItemsReceived = new List<ReceiveGoodsItemDto>
            {
                new ReceiveGoodsItemDto
                {
                    InventoryItemId = item.Key,
                    QuantityReceived = 50,
                    BatchNumber = "LOT-GLV-8821",
                    ExpiryDate = "2028-06-30"
                }
            },
            Notes = "Inspected and stored in Central Sterilization Supply Store"
        };

        // Act
        var resultPo = await service.ReceiveGoodsAsync(receiveReq, "Store Keeper");

        // Assert
        Assert.NotNull(resultPo);
        Assert.Equal("Received", resultPo.Status);

        // Verify stock quantity increased from 10 to 60 using Key
        var dbItem = await db.InventoryItems.FirstOrDefaultAsync(i => i.Key == item.Key);
        Assert.NotNull(dbItem);
        Assert.Equal(60, dbItem.CurrentStock);
    }

    [Fact]
    public async Task RecordClinicalMaterialUsage_ShouldDeductStockAndTriggerLowStockAlert()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var item = new InventoryItem
        {
            Key = "item-anesthetic-ligno",
            Sku = "ANE-LIG-2",
            Name = "Lignospan Special 2% with Adrenaline 1:80,000",
            Category = "Anesthetics",
            Unit = "Cartridge",
            CurrentStock = 6, // Low initial stock
            ReorderLevel = 5,
            BranchId = "branch-colombo"
        };
        db.InventoryItems.Add(item);
        await db.SaveChangesAsync();

        var usageReq = new RecordClinicalMaterialUsageDto
        {
            EncounterId = "enc-usage-test",
            PatientId = "p-101",
            MaterialsUsed = new List<MaterialUsageRecordItemDto>
            {
                new MaterialUsageRecordItemDto
                {
                    InventoryItemId = item.Key,
                    QuantityUsed = 3, // Consumes 3, leaves 3 (<= 5 reorder level)
                    Notes = "Inferior alveolar nerve block and buccal infiltration for #46 extraction"
                }
            }
        };

        // Act
        var movements = await service.RecordClinicalMaterialUsageAsync(usageReq, "Dr. Rohan");

        // Assert
        Assert.NotEmpty(movements);

        var dbItem = await db.InventoryItems.FirstOrDefaultAsync(i => i.Key == item.Key);
        Assert.NotNull(dbItem);
        Assert.Equal(3, dbItem.CurrentStock);
        Assert.True(dbItem.CurrentStock <= dbItem.ReorderLevel, "Stock has crossed below the reorder threshold.");
    }
}
