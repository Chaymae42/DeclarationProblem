using Declaration.Application.DTOs;
using Declaration.Application.Interfaces;
using Declaration.Domain.Entities;
using Declaration.Domain.Enums;
using Microsoft.Extensions.Logging;
using Declaration.Application.Common;

namespace Declaration.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(INotificationRepository repo, ILogger<NotificationService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<ServiceResult<bool>> CreateNotificationAsync(CreateNotificationDto dto)
        {
            if (dto.DeclarationId <= 0) return ServiceResult<bool>.Failure("ID de déclaration invalide");
            if (string.IsNullOrWhiteSpace(dto.Title)) return ServiceResult<bool>.Failure("Le titre est obligatoire");
            if (string.IsNullOrWhiteSpace(dto.Message)) return ServiceResult<bool>.Failure("Le message est obligatoire");

            try
            {
                var n = new Notification
                {
                    DeclarationId = dto.DeclarationId,
                    Title = dto.Title,
                    Message = dto.Message,
                    Priority = dto.Priority,
                    Channel = dto.Channel,
                    RecipientEmail = dto.RecipientEmail,
                    RecipientPhone = dto.RecipientPhone,
                    Status = NotificationStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = dto.CreatedBy
                };

                var id = await _repo.CreateAsync(n);
                return id > 0
                    ? ServiceResult<bool>.Success(true)
                    : ServiceResult<bool>.Failure("Erreur lors de la création");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateNotificationAsync error");
                return ServiceResult<bool>.Failure("Erreur lors de la création");
            }
        }

        public async Task<ServiceResult<List<NotificationDto>>> GetActiveNotificationsAsync()
        {
            try
            {
                var list = await _repo.GetActiveNotificationsAsync();
                var dtos = list.Select(n => new NotificationDto
                {
                    Id = n.Id,
                    DeclarationId = n.DeclarationId,
                    Title = n.Title,
                    Message = n.Message,
                    Priority = n.Priority,
                    Status = n.Status,
                    Channel = n.Channel,
                    CreatedAt = n.CreatedAt,
                    SentAt = n.SentAt,
                    ResolvedAt = n.ResolvedAt,
                    CreatedBy = n.CreatedBy,
                    ResolvedBy = n.ResolvedBy
                }).ToList();

                return ServiceResult<List<NotificationDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetActiveNotificationsAsync error");
                return ServiceResult<List<NotificationDto>>.Failure("Erreur de récupération");
            }
        }

        public async Task<ServiceResult<bool>> ResolveNotificationAsync(int notificationId, string resolvedBy)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(notificationId);
                if (existing == null) return ServiceResult<bool>.Failure("Notification introuvable");

                existing.Status = NotificationStatus.Resolved;
                existing.ResolvedAt = DateTime.UtcNow;
                existing.ResolvedBy = resolvedBy;

                var ok = await _repo.UpdateAsync(existing);
                return ok ? ServiceResult<bool>.Success(true) : ServiceResult<bool>.Failure("Erreur de mise à jour");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ResolveNotificationAsync error");
                return ServiceResult<bool>.Failure("Erreur de résolution");
            }
        }

        public async Task<ServiceResult<bool>> MarkAsReadAsync(int notificationId)
        {
            try
            {
                var ok = await _repo.MarkAsReadAsync(notificationId);
                return ServiceResult<bool>.Success(ok);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MarkAsReadAsync error");
                return ServiceResult<bool>.Failure("Erreur de marquage");
            }
        }
    }
}
