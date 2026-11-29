using System;

namespace DonationHub.Domain.Abstractions;

public class BaseEntity<T>
{
    public T Id { get; set; }
}
