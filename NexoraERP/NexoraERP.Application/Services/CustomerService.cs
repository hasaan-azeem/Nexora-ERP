
using System.Net.Mail;
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class CustomerService : ICustomerService
{
    private const int MaxCustomerCodeLength = 30;
    private const int MaxNameLength = 150;
    private const int MaxPhoneLength = 30;
    private const int MaxEmailLength = 150;
    private const int MaxAddressLength = 300;

    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<CustomerDto>>> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();

        return Result<List<CustomerDto>>.Ok(
            customers.Select(MapToDto).ToList());
    }

    public async Task<Result<List<CustomerDto>>> GetActiveAsync()
    {
        var customers = await _customerRepository.GetActiveAsync();

        return Result<List<CustomerDto>>.Ok(
            customers.Select(MapToDto).ToList());
    }

    public async Task<Result<CustomerDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<CustomerDto>.Fail("Invalid customer ID.");

        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
            return Result<CustomerDto>.Fail("Customer not found.");

        return Result<CustomerDto>.Ok(MapToDto(customer));
    }

    public async Task<Result<CustomerDto>> CreateAsync(CustomerDto dto)
    {
        if (dto == null)
            return Result<CustomerDto>.Fail("Customer data is required.");

        var validationError = ValidateCustomer(dto);

        if (validationError != null)
            return Result<CustomerDto>.Fail(validationError);

        var name = dto.Name.Trim();

        var customerCode = string.IsNullOrWhiteSpace(dto.CustomerCode)
            ? $"CUS-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
            : dto.CustomerCode.Trim();

        if (customerCode.Length > MaxCustomerCodeLength)
        {
            return Result<CustomerDto>.Fail(
                $"Customer code cannot exceed {MaxCustomerCodeLength} characters.");
        }

        if (await _customerRepository.ExistsByCodeAsync(customerCode))
        {
            return Result<CustomerDto>.Fail(
                "A customer with this code already exists.");
        }

        var customer = new Customer
        {
            CustomerCode = customerCode,
            Name = name,
            Phone = NormalizeOptional(dto.Phone),
            Email = NormalizeOptional(dto.Email),
            Address = NormalizeOptional(dto.Address),
            CreditLimit = dto.CreditLimit,
            CurrentBalance = 0,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _customerRepository.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        return Result<CustomerDto>.Ok(
            MapToDto(customer),
            "Customer created successfully.");
    }

    public async Task<Result<CustomerDto>> UpdateAsync(CustomerDto dto)
    {
        if (dto == null)
            return Result<CustomerDto>.Fail("Customer data is required.");

        if (dto.Id <= 0)
            return Result<CustomerDto>.Fail("Valid customer ID is required.");

        var validationError = ValidateCustomer(dto);

        if (validationError != null)
            return Result<CustomerDto>.Fail(validationError);

        var customer = await _customerRepository.GetByIdAsync(dto.Id);

        if (customer == null)
            return Result<CustomerDto>.Fail("Customer not found.");

        var customerCode = string.IsNullOrWhiteSpace(dto.CustomerCode)
            ? customer.CustomerCode
            : dto.CustomerCode.Trim();

        if (customerCode.Length > MaxCustomerCodeLength)
        {
            return Result<CustomerDto>.Fail(
                $"Customer code cannot exceed {MaxCustomerCodeLength} characters.");
        }

        if (!string.Equals(
                customer.CustomerCode,
                customerCode,
                StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _customerRepository
                .GetByCodeAsync(customerCode);

            if (existing != null && existing.Id != customer.Id)
            {
                return Result<CustomerDto>.Fail(
                    "A customer with this code already exists.");
            }
        }

        customer.CustomerCode = customerCode;
        customer.Name = dto.Name.Trim();
        customer.Phone = NormalizeOptional(dto.Phone);
        customer.Email = NormalizeOptional(dto.Email);
        customer.Address = NormalizeOptional(dto.Address);
        customer.CreditLimit = dto.CreditLimit;
        customer.IsActive = dto.IsActive;
        customer.UpdatedAt = DateTime.UtcNow;

        // CurrentBalance is managed by sales and payment transactions.
        await _customerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        return Result<CustomerDto>.Ok(
            MapToDto(customer),
            "Customer updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid customer ID.");

        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
            return Result.Fail("Customer not found.");

        if (!customer.IsActive)
            return Result.Fail("Customer is already inactive.");

        // Soft delete preserves sales and transaction history.
        customer.IsActive = false;
        customer.UpdatedAt = DateTime.UtcNow;

        await _customerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        return Result.Ok("Customer deactivated successfully.");
    }

    private static string? ValidateCustomer(CustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Customer name is required.";

        if (dto.Name.Trim().Length > MaxNameLength)
            return $"Customer name cannot exceed {MaxNameLength} characters.";

        if (dto.CreditLimit < 0)
            return "Credit limit cannot be negative.";

        if (dto.Phone?.Trim().Length > MaxPhoneLength)
            return $"Phone number cannot exceed {MaxPhoneLength} characters.";

        if (dto.Email?.Trim().Length > MaxEmailLength)
            return $"Email cannot exceed {MaxEmailLength} characters.";

        if (!string.IsNullOrWhiteSpace(dto.Email) &&
            !IsValidEmail(dto.Email.Trim()))
        {
            return "Please enter a valid email address.";
        }

        if (dto.Address?.Trim().Length > MaxAddressLength)
            return $"Address cannot exceed {MaxAddressLength} characters.";

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);

            return string.Equals(
                address.Address,
                email,
                StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static CustomerDto MapToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            CustomerCode = customer.CustomerCode,
            Name = customer.Name,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            CreditLimit = customer.CreditLimit,
            CurrentBalance = customer.CurrentBalance,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }
}
