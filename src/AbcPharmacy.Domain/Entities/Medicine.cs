using AbcPharmacy.Domain.Common;

namespace AbcPharmacy.Domain.Entities;

public sealed class Medicine : AggregateRoot
{
    private readonly List<SaleRecord> _saleRecords = [];

    private Medicine()
    {
    }

    public string FullName { get; private set; } = string.Empty;

    public string Notes { get; private set; } = string.Empty;

    public DateOnly ExpiryDate { get; private set; }

    public int Quantity { get; private set; }

    public decimal Price { get; private set; }

    public string Brand { get; private set; } = string.Empty;

    public IReadOnlyCollection<SaleRecord> SaleRecords => _saleRecords.AsReadOnly();

    public static Medicine Create(
        string fullName,
        string notes,
        DateOnly expiryDate,
        int quantity,
        decimal price,
        string brand)
    {
        Validate(fullName, expiryDate, quantity, price, brand);

        return new Medicine
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Notes = notes.Trim(),
            ExpiryDate = expiryDate,
            Quantity = quantity,
            Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero),
            Brand = brand.Trim()
        };
    }

    public static Medicine Rehydrate(
        Guid id,
        string fullName,
        string notes,
        DateOnly expiryDate,
        int quantity,
        decimal price,
        string brand,
        IEnumerable<SaleRecord> saleRecords)
    {
        Validate(fullName, expiryDate, quantity, price, brand);

        var medicine = new Medicine
        {
            Id = id,
            FullName = fullName.Trim(),
            Notes = notes.Trim(),
            ExpiryDate = expiryDate,
            Quantity = quantity,
            Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero),
            Brand = brand.Trim()
        };

        medicine._saleRecords.AddRange(saleRecords);
        return medicine;
    }

    public SaleRecord RecordSale(int quantitySold, DateTime soldAtUtc)
    {
        if (quantitySold <= 0)
        {
            throw new InvalidOperationException("Sale quantity must be greater than zero.");
        }

        if (quantitySold > Quantity)
        {
            throw new InvalidOperationException("Insufficient stock for the requested sale.");
        }

        Quantity -= quantitySold;

        var sale = SaleRecord.Create(Id, quantitySold, Price, soldAtUtc);
        _saleRecords.Add(sale);
        return sale;
    }

    private static void Validate(string fullName, DateOnly expiryDate, int quantity, decimal price, string brand)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new InvalidOperationException("Medicine full name is required.");
        }

        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new InvalidOperationException("Brand is required.");
        }

        if (quantity < 0)
        {
            throw new InvalidOperationException("Quantity cannot be negative.");
        }

        if (price < 0)
        {
            throw new InvalidOperationException("Price cannot be negative.");
        }

        if (expiryDate == default)
        {
            throw new InvalidOperationException("Expiry date is required.");
        }
    }
}
