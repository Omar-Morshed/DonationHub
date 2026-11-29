using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Login;

public record LoginCommand(LoginDTO UserInfo) : IRequest<Result<AuthResponseDTO?>>;
