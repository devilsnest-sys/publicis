using AbcPharmacy.Api.Contracts;
using AbcPharmacy.Application.DTOs;
using AbcPharmacy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcPharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SalesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public SalesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SaleRecordDto>>> GetSales(CancellationToken cancellationToken)
    {
        var sales = await _medicineService.GetSaleRecordsAsync(cancellationToken);
        return Ok(sales);
    }

    [HttpPost]
    public async Task<ActionResult<SaleRecordDto>> RecordSale([FromBody] CreateSaleRequest request, CancellationToken cancellationToken)
    {
        var sale = await _medicineService.RecordSaleAsync(
            new CreateSaleRecordDto(request.MedicineId, request.QuantitySold, request.SoldAtUtc),
            cancellationToken);

        return Ok(sale);
    }
}
