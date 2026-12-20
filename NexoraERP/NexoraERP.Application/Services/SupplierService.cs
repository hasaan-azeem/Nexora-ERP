
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SupplierService(
        ISupplierRepository supplierRepository,
        IUnitOfWork unitOfWork)
    {
        _supplierRepository = supplierRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<SupplierDto>>> GetAllAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();

        return Result<List<SupplierDto>>.Ok(
            suppliers.Select(MapToDto).ToList());
    }

    public async Task<Result<List<SupplierDto>>> GetActiveAsync()
    {
        var suppliers = await _supplierRepository.GetActiveAsync();

        return Result<List<SupplierDto>>.Ok(
            suppliers.Select(MapToDto).ToList());
    }

    public async Task<Result<SupplierDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<SupplierDto>.Fail("Invalid supplier ID.");

        var supplier = await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
            return Result<SupplierDto>.Fail("Supplier not found.");

        return Result<SupplierDto>.Ok(MapToDto(supplier));
    }

    public async Task<Result<SupplierDto>> CreateAsync(SupplierDto dto)
    {
        if (dto == null)
            return Result<SupplierDto>.Fail("Supplier data is required.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SupplierDto>.Fail("Supplier name is required.");

        if (dto.CreditLimit < 0)
            return Result<SupplierDto>.Fail("Credit limit cannot be negative.");

        var supplierCode = string.IsNullOrWhiteSpace(dto.SupplierCode)
            ? $"SUP-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
            : dto.SupplierCode.Trim();

        if (await _supplierRepository.ExistsByCodeAsync(supplierCode))
            return Result<SupplierDto>.Fail(
                "A supplier with this code already exists.");

        var supplier = new Supplier
        {
            SupplierCode = supplierCode,
            Name = dto.Name.Trim(),
            ContactPerson = NormalizeOptional(dto.ContactPerson),
            Phone = NormalizeOptional(dto.Phone),
            Email = NormalizeOptional(dto.Email),
            Address = NormalizeOptional(dto.Address),
            CreditLimit = dto.CreditLimit,
            CurrentBalance = 0,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _supplierRepository.AddAsync(supplier);
        await _unitOfWork.SaveChangesAsync();

        var created = await _supplierRepository.GetByIdAsync(supplier.Id);

        if (created == null)
            return Result<SupplierDto>.Fail(
                "Supplier was created but could not be retrieved.");

        return Result<SupplierDto>.Ok(
            MapToDto(created), "Supplier created successfully.");
    }

    public async Task<Result<SupplierDto>> UpdateAsync(SupplierDto dto)
    {
        if (dto == null)
            return Result<SupplierDto>.Fail("Supplier data is required.");

        if (dto.Id <= 0)
            return Result<SupplierDto>.Fail("Valid supplier ID is required.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SupplierDto>.Fail("Supplier name is required.");

        if (dto.CreditLimit < 0)
            return Result<SupplierDto>.Fail("Credit limit cannot be negative.");

        var supplier = await _supplierRepository.GetByIdAsync(dto.Id);

        if (supplier == null)
            return Result<SupplierDto>.Fail("Supplier not found.");

        var supplierCode = string.IsNullOrWhiteSpace(dto.SupplierCode)
            ? supplier.SupplierCode
            : dto.SupplierCode.Trim();

        if (!string.Equals(
                supplierCode,
                supplier.SupplierCode,
                StringComparison.OrdinalIgnoreCase) &&
            await _supplierRepository.ExistsByCodeAsync(supplierCode))
        {
            return Result<SupplierDto>.Fail(
                "A supplier with this code already exists.");
        }

        supplier.SupplierCode = supplierCode;
        supplier.Name = dto.Name.Trim();
        supplier.ContactPerson = NormalizeOptional(dto.ContactPerson);
        supplier.Phone = NormalizeOptional(dto.Phone);
        supplier.Email = NormalizeOptional(dto.Email);
        supplier.Address = NormalizeOptional(dto.Address);
        supplier.CreditLimit = dto.CreditLimit;
        supplier.IsActive = dto.IsActive;
        supplier.UpdatedAt = DateTime.UtcNow;

        // CurrentBalance is managed by purchase and payment transactions.
        await _supplierRepository.UpdateAsync(supplier);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _supplierRepository.GetByIdAsync(supplier.Id);

        if (updated == null)
            return Result<SupplierDto>.Fail(
                "Supplier was updated but could not be retrieved.");

        return Result<SupplierDto>.Ok(
            MapToDto(updated), "Supplier updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid supplier ID.");

        var supplier = await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
            return Result.Fail("Supplier not found.");

        // Deactivate rather than physically delete financial records.
        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.UtcNow;

        await _supplierRepository.UpdateAsync(supplier);
        await _unitOfWork.SaveChangesAsync();

        return Result.Ok("Supplier deactivated successfully.");
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static SupplierDto MapToDto(Supplier supplier)
    {
        return new SupplierDto
        {
            Id = supplier.Id,
            SupplierCode = supplier.SupplierCode,
            Name = supplier.Name,
            ContactPerson = supplier.ContactPerson,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address,
            CreditLimit = supplier.CreditLimit,
            CurrentBalance = supplier.CurrentBalance,
            IsActive = supplier.IsActive,
            CreatedAt = supplier.CreatedAt,
            UpdatedAt = supplier.UpdatedAt
        };
    }
}
