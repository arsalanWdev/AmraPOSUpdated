using System;

namespace AmraPOS
{
    public class ActivityLog
    {
        public DateTime LogTime { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }

        public ActivityLog(DateTime logTime, string userName, string action)
        {
            LogTime = logTime;
            UserName = userName;
            Action = action;
        }
    }
}
