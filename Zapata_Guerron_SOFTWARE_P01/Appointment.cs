using System;
using System.Collections.Generic;
using System.Text;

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
                throw new BusinessRuleException("El id del dentista es requerido");

            }
        }
        {
            
        }
        public void Cancel (AppointmentStatus) {
            if(Appointment.Status != AppoinmentStatus.Completed) {
                throw new BusinessRuleException("No se puede modificar el estado de una cita que no esta agendada");
            }
        }
    }
}
