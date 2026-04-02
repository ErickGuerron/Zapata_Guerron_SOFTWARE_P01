namespace Zapata_Guerron_SOFTWARE_P01
{
    public class Appointment
    {
        public Guid Id { get; }

        public PatientId PatientId { get; }

        public DentistId DentistId { get; }
        public AppointmentStatus Status { get; }

        //Para mejorar la busqueda

        public Patient? Patient;
        public Dentist? Dentist;


        public Appointment(PatientId patientId, DentistId dentistId) {
            if (patientId is null) {
                throw new BusinessRuleException("El id del paciente es requerido");
            }
            if (dentistId is null)
            {
                throw new BusinessRuleException("El id del dentista es requerido")
            }
            Status=AppointmentStatus.Schedule;
            PatientId=patientId;
            DentistId=dentistId;
            Id = Guid.CreateVersion7;
        }
        
        public void Cancel () {
            if(Appointment.Status != AppoinmentStatus.Completed) {
                throw new BusinessRuleException("No se puede modificar el estado de una cita que no esta agendada");
            }
            Status = AppointmentStatus.Canceled;

        }
        public void Complete()
        {
            if (Appointment.Status != AppoinmentStatus.Completed)
            {
                throw new BusinessRuleException("No se puede modificar el estado de una cita que no esta agendada");
            }
            Status = AppointmentStatus.Complete;
        }
    }
}
