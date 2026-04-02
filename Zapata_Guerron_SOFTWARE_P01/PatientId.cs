namespace Zapata_Guerron_SOFTWARE_P01
{
    public record PatientId
    {
        public static PatientId New() => new(Guid.NewGuid());
    }
}
