using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Mail;

namespace PrintNest.Domain.ValueObjects;

public sealed class Email
{
    public string Value { get; }
    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty", nameof(value));

        value = value.Trim().ToLowerInvariant();

        try
        {
            var mailAddress = new MailAddress(value);
            if (mailAddress.Address != value)
            {
                throw new ArgumentException(
                    "Invalid email address", nameof(value));
            }
        }
        catch (FormatException)
        {
            throw new ArgumentException(
                "Invalid email address", nameof(value));
        }

        return new Email(value);
    }

    public override string ToString()
    {
        return Value;
    }
}