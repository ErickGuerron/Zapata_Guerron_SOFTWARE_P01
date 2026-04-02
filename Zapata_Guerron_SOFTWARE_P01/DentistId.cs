namespace Zapata_Guerron_SOFTWARE_P01
{
    public record DentistId
    {
        public static DentistId New() => new(Guid.NewGuid());
    }
}
