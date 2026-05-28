using System.Collections.Generic;

namespace AdagpsWorkers
{
    public static class ErrorString
    {
        public static List<string> Error = new()
        {
            "\"error\":\"NotRegistered\"",
            "\"error\":\"MismatchSenderId\"",
            "\"error\":\"InvalidRegistration\"",
            "\"error\":\"InvalidApnsCredential\""
        };
    }

    public static class Global
    {
        public static bool IsLoggingEnabled { get; set; }
        public static string ApiKey { get; set; }
        public static string ConnectString { get; set; }
        public static int AdaUpdateTime { get; set; }
        public static int RouteUpdateTime { get; set; }
        public static string NearRenewalDocsScheduleTime { get; set; }
        public static string OverRenewalDocsScheduleTime { get; set; }
        public static int OverETDETAUpdateTime { get; set; }
        public static int ReminderWorkUpdateTime { get; set; }
        public static int ReminderCoordinatorUpdateTime { get; set; }
        public static string ReminderTheNormExceededScheduleTime { get; set; }
        public static string ReminderToleranceExceededScheduleTime { get; set; }
        public static string JobDriverRealMeal { get; set; }
        public static string KimTinToken { get; set; }
        public static int MaintenanceSupplyPriceScheduleTime { get; set; }
    }
}