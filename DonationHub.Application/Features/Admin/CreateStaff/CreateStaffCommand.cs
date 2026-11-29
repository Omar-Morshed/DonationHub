using DonationHub.Application.Features.Admin.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Admin.CreateStaff;

public record CreateStaffCommand(CreateStaffRequestDTO Request) : IRequest<Result>;
