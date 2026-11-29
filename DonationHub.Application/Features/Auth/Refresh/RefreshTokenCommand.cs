using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Refresh;

public record RefreshTokenCommand(string? RefreshToken) : IRequest<Result<AuthResponseDTO?>>;
