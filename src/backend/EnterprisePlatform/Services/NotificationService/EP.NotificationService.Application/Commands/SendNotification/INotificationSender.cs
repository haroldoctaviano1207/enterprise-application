using EP.BuildingBlocks.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.NotificationService.Application.Commands.SendNotification
{
    public interface INotificationSender
    {
        Task<bool> SendAsync(Notification notification, CancellationToken ct = default);
    }
}
