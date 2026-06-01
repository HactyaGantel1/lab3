using CoreLib.Common.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Study.Lab3.Storage.Database;
using Study.Lab3.Storage.Models.VegetableWarehouse;

namespace Study.Lab3.Web.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class VegetableWarehouseController : ControllerBase
{
    private readonly DataContext _dataContext;

    public VegetableWarehouseController(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    #region Products

    [HttpPost(nameof(CreateProduct))]
    public async Task<ActionResult<Guid>> CreateProduct(
        CreateVegetableProductDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BusinessLogicException("Название овоща не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.Variety))
            throw new BusinessLogicException("Сорт овоща не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.CountryOfOrigin))
            throw new BusinessLogicException("Страна происхождения не может быть пустой");

        if (dto.PricePerKg <= 0)
            throw new BusinessLogicException("Цена за килограмм должна быть больше 0");

        if (dto.QuantityKg < 0)
            throw new BusinessLogicException("Количество не может быть отрицательным");

        if (await _dataContext.VegetableProducts.AnyAsync(
                x => x.Name == dto.Name && x.Variety == dto.Variety,
                cancellationToken))
        {
            throw new BusinessLogicException(
                $"Овощ \"{dto.Name}\" сорта \"{dto.Variety}\" уже существует");
        }

        var product = new VegetableProduct
        {
            IsnVegetableProduct = Guid.NewGuid(),
            Name = dto.Name,
            Variety = dto.Variety,
            CountryOfOrigin = dto.CountryOfOrigin,
            PricePerKg = dto.PricePerKg,
            QuantityKg = dto.QuantityKg
        };

        await _dataContext.VegetableProducts.AddAsync(product, cancellationToken);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(product.IsnVegetableProduct);
    }

    [HttpGet(nameof(GetProducts))]
    public async Task<ActionResult<VegetableProductDto[]>> GetProducts(
        CancellationToken cancellationToken)
    {
        var products = await _dataContext.VegetableProducts
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Variety)
            .Select(x => new VegetableProductDto
            {
                IsnVegetableProduct = x.IsnVegetableProduct,
                Name = x.Name,
                Variety = x.Variety,
                CountryOfOrigin = x.CountryOfOrigin,
                PricePerKg = x.PricePerKg,
                QuantityKg = x.QuantityKg
            })
            .ToArrayAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet(nameof(GetProductById))]
    public async Task<ActionResult<VegetableProductDto>> GetProductById(
        Guid isnVegetableProduct,
        CancellationToken cancellationToken)
    {
        var product = await _dataContext.VegetableProducts
            .AsNoTracking()
            .Where(x => x.IsnVegetableProduct == isnVegetableProduct)
            .Select(x => new VegetableProductDto
            {
                IsnVegetableProduct = x.IsnVegetableProduct,
                Name = x.Name,
                Variety = x.Variety,
                CountryOfOrigin = x.CountryOfOrigin,
                PricePerKg = x.PricePerKg,
                QuantityKg = x.QuantityKg
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BusinessLogicException(
                $"Овощ с идентификатором \"{isnVegetableProduct}\" не существует");

        return Ok(product);
    }

    [HttpPut(nameof(UpdateProduct))]
    public async Task<ActionResult<Guid>> UpdateProduct(
        UpdateVegetableProductDto dto,
        CancellationToken cancellationToken)
    {
        var product = await _dataContext.VegetableProducts
            .FirstOrDefaultAsync(x => x.IsnVegetableProduct == dto.IsnVegetableProduct, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Овощ с идентификатором \"{dto.IsnVegetableProduct}\" не существует");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BusinessLogicException("Название овоща не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.Variety))
            throw new BusinessLogicException("Сорт овоща не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.CountryOfOrigin))
            throw new BusinessLogicException("Страна происхождения не может быть пустой");

        if (dto.PricePerKg <= 0)
            throw new BusinessLogicException("Цена за килограмм должна быть больше 0");

        if (dto.QuantityKg < 0)
            throw new BusinessLogicException("Количество не может быть отрицательным");

        product.Name = dto.Name;
        product.Variety = dto.Variety;
        product.CountryOfOrigin = dto.CountryOfOrigin;
        product.PricePerKg = dto.PricePerKg;
        product.QuantityKg = dto.QuantityKg;

        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(product.IsnVegetableProduct);
    }

    [HttpDelete(nameof(DeleteProduct))]
    public async Task<ActionResult> DeleteProduct(
        Guid isnVegetableProduct,
        CancellationToken cancellationToken)
    {
        var product = await _dataContext.VegetableProducts
            .FirstOrDefaultAsync(x => x.IsnVegetableProduct == isnVegetableProduct, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Овощ с идентификатором \"{isnVegetableProduct}\" не существует");

        _dataContext.VegetableProducts.Remove(product);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    #endregion

    #region Suppliers

    [HttpPost(nameof(CreateSupplier))]
    public async Task<ActionResult<Guid>> CreateSupplier(
        CreateVegetableSupplierDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyName))
            throw new BusinessLogicException("Название компании не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.ContactPerson))
            throw new BusinessLogicException("Контактное лицо не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.Phone))
            throw new BusinessLogicException("Телефон поставщика не может быть пустым");

        if (await _dataContext.VegetableSuppliers.AnyAsync(
                x => x.Phone == dto.Phone,
                cancellationToken))
        {
            throw new BusinessLogicException(
                $"Поставщик с телефоном \"{dto.Phone}\" уже существует");
        }

        var supplier = new VegetableSupplier
        {
            IsnVegetableSupplier = Guid.NewGuid(),
            CompanyName = dto.CompanyName,
            ContactPerson = dto.ContactPerson,
            Phone = dto.Phone,
            Email = dto.Email
        };

        await _dataContext.VegetableSuppliers.AddAsync(supplier, cancellationToken);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(supplier.IsnVegetableSupplier);
    }

    [HttpGet(nameof(GetSuppliers))]
    public async Task<ActionResult<VegetableSupplierDto[]>> GetSuppliers(
        CancellationToken cancellationToken)
    {
        var suppliers = await _dataContext.VegetableSuppliers
            .AsNoTracking()
            .OrderBy(x => x.CompanyName)
            .Select(x => new VegetableSupplierDto
            {
                IsnVegetableSupplier = x.IsnVegetableSupplier,
                CompanyName = x.CompanyName,
                ContactPerson = x.ContactPerson,
                Phone = x.Phone,
                Email = x.Email
            })
            .ToArrayAsync(cancellationToken);

        return Ok(suppliers);
    }

    [HttpGet(nameof(GetSupplierById))]
    public async Task<ActionResult<VegetableSupplierDto>> GetSupplierById(
        Guid isnVegetableSupplier,
        CancellationToken cancellationToken)
    {
        var supplier = await _dataContext.VegetableSuppliers
            .AsNoTracking()
            .Where(x => x.IsnVegetableSupplier == isnVegetableSupplier)
            .Select(x => new VegetableSupplierDto
            {
                IsnVegetableSupplier = x.IsnVegetableSupplier,
                CompanyName = x.CompanyName,
                ContactPerson = x.ContactPerson,
                Phone = x.Phone,
                Email = x.Email
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BusinessLogicException(
                $"Поставщик с идентификатором \"{isnVegetableSupplier}\" не существует");

        return Ok(supplier);
    }

    [HttpPut(nameof(UpdateSupplier))]
    public async Task<ActionResult<Guid>> UpdateSupplier(
        UpdateVegetableSupplierDto dto,
        CancellationToken cancellationToken)
    {
        var supplier = await _dataContext.VegetableSuppliers
            .FirstOrDefaultAsync(x => x.IsnVegetableSupplier == dto.IsnVegetableSupplier, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Поставщик с идентификатором \"{dto.IsnVegetableSupplier}\" не существует");

        if (string.IsNullOrWhiteSpace(dto.CompanyName))
            throw new BusinessLogicException("Название компании не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.ContactPerson))
            throw new BusinessLogicException("Контактное лицо не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.Phone))
            throw new BusinessLogicException("Телефон поставщика не может быть пустым");

        supplier.CompanyName = dto.CompanyName;
        supplier.ContactPerson = dto.ContactPerson;
        supplier.Phone = dto.Phone;
        supplier.Email = dto.Email;

        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(supplier.IsnVegetableSupplier);
    }

    [HttpDelete(nameof(DeleteSupplier))]
    public async Task<ActionResult> DeleteSupplier(
        Guid isnVegetableSupplier,
        CancellationToken cancellationToken)
    {
        var supplier = await _dataContext.VegetableSuppliers
            .FirstOrDefaultAsync(x => x.IsnVegetableSupplier == isnVegetableSupplier, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Поставщик с идентификатором \"{isnVegetableSupplier}\" не существует");

        _dataContext.VegetableSuppliers.Remove(supplier);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    #endregion

    #region Workers

    [HttpPost(nameof(CreateWorker))]
    public async Task<ActionResult<Guid>> CreateWorker(
        CreateWarehouseWorkerDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new BusinessLogicException("Имя работника не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new BusinessLogicException("Фамилия работника не может быть пустой");

        if (string.IsNullOrWhiteSpace(dto.Position))
            throw new BusinessLogicException("Должность работника не может быть пустой");

        if (dto.Salary < 0)
            throw new BusinessLogicException("Зарплата не может быть отрицательной");

        var worker = new WarehouseWorker
        {
            IsnWarehouseWorker = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Position = dto.Position,
            Salary = dto.Salary
        };

        await _dataContext.WarehouseWorkers.AddAsync(worker, cancellationToken);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(worker.IsnWarehouseWorker);
    }

    [HttpGet(nameof(GetWorkers))]
    public async Task<ActionResult<WarehouseWorkerDto[]>> GetWorkers(
        CancellationToken cancellationToken)
    {
        var workers = await _dataContext.WarehouseWorkers
            .AsNoTracking()
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Select(x => new WarehouseWorkerDto
            {
                IsnWarehouseWorker = x.IsnWarehouseWorker,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Position = x.Position,
                Salary = x.Salary
            })
            .ToArrayAsync(cancellationToken);

        return Ok(workers);
    }

    [HttpGet(nameof(GetWorkerById))]
    public async Task<ActionResult<WarehouseWorkerDto>> GetWorkerById(
        Guid isnWarehouseWorker,
        CancellationToken cancellationToken)
    {
        var worker = await _dataContext.WarehouseWorkers
            .AsNoTracking()
            .Where(x => x.IsnWarehouseWorker == isnWarehouseWorker)
            .Select(x => new WarehouseWorkerDto
            {
                IsnWarehouseWorker = x.IsnWarehouseWorker,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Position = x.Position,
                Salary = x.Salary
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BusinessLogicException(
                $"Работник с идентификатором \"{isnWarehouseWorker}\" не существует");

        return Ok(worker);
    }

    [HttpPut(nameof(UpdateWorker))]
    public async Task<ActionResult<Guid>> UpdateWorker(
        UpdateWarehouseWorkerDto dto,
        CancellationToken cancellationToken)
    {
        var worker = await _dataContext.WarehouseWorkers
            .FirstOrDefaultAsync(x => x.IsnWarehouseWorker == dto.IsnWarehouseWorker, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Работник с идентификатором \"{dto.IsnWarehouseWorker}\" не существует");

        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new BusinessLogicException("Имя работника не может быть пустым");

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new BusinessLogicException("Фамилия работника не может быть пустой");

        if (string.IsNullOrWhiteSpace(dto.Position))
            throw new BusinessLogicException("Должность работника не может быть пустой");

        if (dto.Salary < 0)
            throw new BusinessLogicException("Зарплата не может быть отрицательной");

        worker.FirstName = dto.FirstName;
        worker.LastName = dto.LastName;
        worker.Position = dto.Position;
        worker.Salary = dto.Salary;

        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok(worker.IsnWarehouseWorker);
    }

    [HttpDelete(nameof(DeleteWorker))]
    public async Task<ActionResult> DeleteWorker(
        Guid isnWarehouseWorker,
        CancellationToken cancellationToken)
    {
        var worker = await _dataContext.WarehouseWorkers
            .FirstOrDefaultAsync(x => x.IsnWarehouseWorker == isnWarehouseWorker, cancellationToken)
            ?? throw new BusinessLogicException(
                $"Работник с идентификатором \"{isnWarehouseWorker}\" не существует");

        _dataContext.WarehouseWorkers.Remove(worker);
        await _dataContext.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    #endregion
}

public sealed record CreateVegetableProductDto
{
    public string Name { get; init; }
    public string Variety { get; init; }
    public string CountryOfOrigin { get; init; }
    public decimal PricePerKg { get; init; }
    public decimal QuantityKg { get; init; }
}

public sealed record UpdateVegetableProductDto
{
    public Guid IsnVegetableProduct { get; init; }
    public string Name { get; init; }
    public string Variety { get; init; }
    public string CountryOfOrigin { get; init; }
    public decimal PricePerKg { get; init; }
    public decimal QuantityKg { get; init; }
}

public sealed record VegetableProductDto
{
    public Guid IsnVegetableProduct { get; init; }
    public string Name { get; init; }
    public string Variety { get; init; }
    public string CountryOfOrigin { get; init; }
    public decimal PricePerKg { get; init; }
    public decimal QuantityKg { get; init; }
}

public sealed record CreateVegetableSupplierDto
{
    public string CompanyName { get; init; }
    public string ContactPerson { get; init; }
    public string Phone { get; init; }
    public string Email { get; init; }
}

public sealed record UpdateVegetableSupplierDto
{
    public Guid IsnVegetableSupplier { get; init; }
    public string CompanyName { get; init; }
    public string ContactPerson { get; init; }
    public string Phone { get; init; }
    public string Email { get; init; }
}

public sealed record VegetableSupplierDto
{
    public Guid IsnVegetableSupplier { get; init; }
    public string CompanyName { get; init; }
    public string ContactPerson { get; init; }
    public string Phone { get; init; }
    public string Email { get; init; }
}

public sealed record CreateWarehouseWorkerDto
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Position { get; init; }
    public decimal Salary { get; init; }
}

public sealed record UpdateWarehouseWorkerDto
{
    public Guid IsnWarehouseWorker { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Position { get; init; }
    public decimal Salary { get; init; }
}

public sealed record WarehouseWorkerDto
{
    public Guid IsnWarehouseWorker { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Position { get; init; }
    public decimal Salary { get; init; }
}