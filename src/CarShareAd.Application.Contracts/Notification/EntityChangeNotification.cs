using System;
using System.Collections.Generic;
using System.Text;
using CarShareAd.Enums;

namespace CarShareAd.Notification
{
    public class EntityChangeNotification
    {
        public Guid Id { get; set; }
        public NotificationEntityType EntityType { get; set; }
        public NotificationType NotificationType { get; set; }
        public bool TargetAll { get; set; }
        public List<Guid> TargetTablets { get; set; } = [];
    }
}
