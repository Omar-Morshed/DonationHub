using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Register;

public record RegisterCommand(RegistrationDTO UserInfo) : IRequest<Result>;

