namespace IconMM.Transit.MieTracker.Domain.Configuration;

public static class DomainConfiguration
{
    public static class SerilogConfiguration
    {
        public const string WindowsPathLog = "C:/Deneva/resources/Log";
        public const string LinuxPathLog = "/var/log/applog";
    }

    public static class CronExpressions
    {
        public const string SynchronizeData = "*/5 * * * *";
    }

    public static class StreamDataBatchSize
    {
        public const string TrainRoutesFromMieTracking = "11000";
        public const string TrainRoutesFromTransIt = "10000";
    }

    public static class MongoDb
    {
        public const string UserName = "LnWEcT1Cf1DPacy4e1gmSg==";
        public const string Password = "jzhNbS9XXgZ30sRkD4030g==";

        public const string ConnectionString =
            "mongodb://{UserName}:{Password}@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019";
        public const string DatabaseName = "mie-tracking";
    }
    
    public static class MySql
    {
        public const string UserName = "3hq+9YgectJeAGd/1ltADA==";
        public const string Password = "X2ZVy1YSWWoESmM0chZl3w==";

        public const string ConnectionString =
            "User ID={UserName};Password={Password};Host=172.16.3.100;Port=3307;Database=transit_mmad;" +
            "Protocol=TCP;Compress=false;Pooling=true;Min Pool Size=0;Max Pool Size=400;TreatTinyAsBoolean=false;" +
            "SSL Mode=None;AllowPublicKeyRetrieval=True;AllowLoadLocalInfile=true";
    }
    
    public static class Cache
    {
        public const string BaseExpirationInMinutes = "40";
        public const string AmqpExpirationConnection = "40";
        public const string MqttExpirationConnection = "40";
        public const string SiaWebSocketExpirationConnection = "40";
        public const string WebSocketExpirationConnection = "40";
        public const string GetControlPointByNemonicUseCase = "3";
        public const string GetTriggersByExternalSystemIdUseCase = "1";
    }
}