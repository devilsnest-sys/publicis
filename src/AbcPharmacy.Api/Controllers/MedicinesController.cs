using AbcPharmacy.Api.Contracts;
using AbcPharmacy.Application.DTOs;
using AbcPharmacy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcPharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicinesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MedicineDto>>> GetMedicines([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var medicines = await _medicineService.GetMedicinesAsync(search, cancellationToken);
        return Ok(medicines);
    }

    [HttpPost]
    public async Task<ActionResult<MedicineDto>> AddMedicine([FromBody] CreateMedicineRequest request, CancellationToken cancellationToken)
    {
        var medicine = await _medicineService.AddMedicineAsync(
            new CreateMedicineDto(request.FullName, request.Notes, request.ExpiryDate, request.Quantity, request.Price, request.Brand),
            cancellationToken);

        return CreatedAtAction(nameof(GetMedicines), new { id = medicine.Id }, medicine);
    }
}
