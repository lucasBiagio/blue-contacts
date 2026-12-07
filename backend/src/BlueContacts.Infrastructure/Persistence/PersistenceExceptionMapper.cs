using BlueContacts.Application.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BlueContacts.Infrastructure.Persistence;

internal static class PersistenceExceptionMapper
{
    internal static Exception Map(DbUpdateException exception)
    {
        if (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "ux_contacts_owner_normalized_email"
            })
        {
            return new ConflictException("A contact with this email already exists in your address book.");
        }

        return exception;
    }
}
