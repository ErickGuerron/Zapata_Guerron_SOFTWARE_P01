using System;
using System.Collections.Generic;
using System.Text;

namespace Zapata_Guerron_SOFTWARE_P01
{
    public class Appointment
    {
        public Guid Id { get; }

        public Guid PatientId { get; }

        public Guid DentistId { get; }
        public AppointmentStatus Status { get; }

        public void Cancel (AppointmentStatus) {
            if(Appointment.Status != AppoinmentStatus.Completed) { 
                throw new BusinessRuleException("No se puede modificar el estado de una clase 
            }
        }
    }
}
