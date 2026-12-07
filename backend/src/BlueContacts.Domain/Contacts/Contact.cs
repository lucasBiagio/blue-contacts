namespace BlueContacts.Domain.Contacts;

public sealed class Contact
{
    private Contact()
    {
    }

    private Contact(
        Guid id,
        Guid ownerId,
        string name,
        string email,
        string normalizedEmail,
        string phone,
        DateTime timestampUtc)
    {
        Id = id;
        OwnerId = ownerId;
        Name = name;
        Email = email;
        NormalizedEmail = normalizedEmail;
        Phone = phone;
        CreatedAtUtc = timestampUtc;
        UpdatedAtUtc = timestampUtc;
    }

    public Guid Id { get; private set; }

    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string NormalizedEmail { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public bool IsFavorite { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public static Contact Create(Guid ownerId, string name, string email, string phone, DateTime timestampUtc)
    {
        if (ownerId == Guid.Empty)
        {
            throw new DomainValidationException("ownerId", "Owner is required.");
        }

        EnsureUtc(timestampUtc, "timestampUtc");
        var validatedName = ValidateName(name);
        var validatedEmail = ValidateEmail(email);
        var normalizedPhone = NormalizePhone(phone);

        return new Contact(
            Guid.NewGuid(),
            ownerId,
            validatedName,
            validatedEmail,
            NormalizeEmail(validatedEmail),
            normalizedPhone,
            timestampUtc);
    }

    public void Update(string name, string email, string phone, DateTime timestampUtc)
    {
        EnsureUtc(timestampUtc, "timestampUtc");
        Name = ValidateName(name);
        Email = ValidateEmail(email);
        NormalizedEmail = NormalizeEmail(Email);
        Phone = NormalizePhone(phone);
        UpdatedAtUtc = timestampUtc;
    }

    public void SetFavorite(bool isFavorite, DateTime timestampUtc)
    {
        EnsureUtc(timestampUtc, "timestampUtc");

        if (IsFavorite == isFavorite)
        {
            return;
        }

        IsFavorite = isFavorite;
        UpdatedAtUtc = timestampUtc;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

    public static string NormalizePhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new DomainValidationException("phone", "Phone is required.");
        }

        var digits = new char[phone.Length];
        var count = 0;

        foreach (var character in phone)
        {
            if (char.IsDigit(character))
            {
                digits[count++] = character;
                continue;
            }

            if (character is ' ' or '-' or '(' or ')')
            {
                continue;
            }

            throw new DomainValidationException("phone", "Phone contains invalid characters.");
        }

        var normalized = new string(digits, 0, count);
        if (normalized.Length is not (10 or 11)
            || normalized[0] == '0'
            || normalized[1] == '0')
        {
            throw new DomainValidationException("phone", "Phone must contain a Brazilian DDD and 10 or 11 digits.");
        }

        return normalized;
    }

    private static string ValidateName(string name)
    {
        var trimmed = name?.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length is < 2 or > 100)
        {
            throw new DomainValidationException("name", "Name must contain between 2 and 100 characters.");
        }

        return trimmed;
    }

    private static string ValidateEmail(string email)
    {
        var trimmed = email?.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > 254)
        {
            throw new DomainValidationException("email", "Email is required and must contain at most 254 characters.");
        }

        var atIndex = trimmed.IndexOf('@', StringComparison.Ordinal);
        if (atIndex <= 0
            || atIndex != trimmed.LastIndexOf('@')
            || atIndex == trimmed.Length - 1
            || trimmed.Contains(' ')
            || trimmed[(atIndex + 1)..].IndexOf('.', StringComparison.Ordinal) <= 0)
        {
            throw new DomainValidationException("email", "Email is invalid.");
        }

        return trimmed;
    }

    private static void EnsureUtc(DateTime value, string field)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new DomainValidationException(field, "Timestamp must be UTC.");
        }
    }
}
