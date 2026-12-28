using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class InventoryController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public InventoryController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<InventoryItemDto>>>> GetInventory(
        [FromQuery] string? category,
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken ct)
    {
        var list = await _service.GetInventoryAsync(category, branchId, status, search, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> GetInventoryItemById(string id, CancellationToken ct)
    {
        var item = await _service.GetInventoryItemByIdAsync(id, ct);
        if (item == null)
            return NotFoundResponse<InventoryItemDto>($"Inventory item '{id}' not found.");
        return Success(item);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> CreateInventoryItem([FromBody] InventoryItemDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var item = await _service.CreateInventoryItemAsync(dto, op, ct);
        return CreatedResponse(item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> UpdateInventoryItem(string id, [FromBody] InventoryItemDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var item = await _service.UpdateInventoryItemAsync(id, dto, op, ct);
        if (item == null)
            return NotFoundResponse<InventoryItemDto>($"Inventory item '{id}' not found.");
        return Success(item);
    }

    public class AdjustStockRequest
    {
        public string ItemId { get; set; } = string.Empty;
        public decimal Delta { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    [HttpPost("adjust")]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> AdjustStock([FromBody] AdjustStockRequest req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var item = await _service.AdjustStockAsync(req.ItemId, req.Delta, req.Reason, op, ct);
        return Success(item, "Stock level adjusted successfully.");
    }

    [HttpPost("transfer")]
    public async Task<ActionResult<ApiResponse<StockMovementDto>>> TransferStock([FromBody] StockTransferRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var move = await _service.TransferStockAsync(req, op, ct);
        return Success(move, "Stock transfer recorded successfully.");
    }

    [HttpGet("movements")]
    public async Task<ActionResult<ApiResponse<List<StockMovementDto>>>> GetStockMovements(
        [FromQuery] string? itemId,
        [FromQuery] string? movementType,
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var list = await _service.GetStockMovementsAsync(itemId, movementType, branchId, ct);
        return Success(list);
    }

    [HttpGet("procedure-materials")]
    public async Task<ActionResult<ApiResponse<List<ProcedureMaterialConfigDto>>>> GetProcedureMaterialConfigs(CancellationToken ct)
    {
        var list = await _service.GetProcedureMaterialConfigsAsync(ct);
        return Success(list);
    }

    [HttpPost("procedure-materials")]
    public async Task<ActionResult<ApiResponse<ProcedureMaterialConfigDto>>> SaveProcedureMaterialConfig(
        [FromBody] ProcedureMaterialConfigDto dto,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var res = await _service.SaveProcedureMaterialConfigAsync(dto, op, ct);
        return Success(res, "Procedure-to-material configuration saved.");
    }

    [HttpPost("clinical-consumption")]
    public async Task<ActionResult<ApiResponse<List<StockMovementDto>>>> RecordClinicalMaterialUsage(
        [FromBody] RecordClinicalMaterialUsageDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var moves = await _service.RecordClinicalMaterialUsageAsync(req, op, ct);
        return Success(moves, "Actual clinical material usage recorded into stock ledger.");
    }

    [HttpGet("purchase-orders")]
    public async Task<ActionResult<ApiResponse<List<PurchaseOrderDto>>>> GetPurchaseOrders(
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var list = await _service.GetPurchaseOrdersAsync(branchId, status, ct);
        return Success(list);
    }

    [HttpGet("purchase-orders/{id}")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> GetPurchaseOrderById(string id, CancellationToken ct)
    {
        var po = await _service.GetPurchaseOrderByIdAsync(id, ct);
        if (po == null)
            return NotFoundResponse<PurchaseOrderDto>($"Purchase Order '{id}' not found.");
        return Success(po);
    }

    [HttpPost("purchase-orders")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> CreatePurchaseOrder([FromBody] PurchaseOrderDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var po = await _service.CreatePurchaseOrderAsync(dto, op, ct);
        return CreatedResponse(po);
    }

    [HttpPost("goods-received")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> ReceiveGoods(
        [FromBody] ReceiveGoodsRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var po = await _service.ReceiveGoodsAsync(req, op, ct);
        return Success(po, "Goods received note processed and physical inventory updated.");
    }

    [HttpGet("valuation-summary")]
    public async Task<ActionResult<ApiResponse<InventoryValuationSummaryDto>>> GetInventoryValuationSummary(
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var summary = await _service.GetInventoryValuationSummaryAsync(branchId, ct);
        return Success(summary);
    }
}
