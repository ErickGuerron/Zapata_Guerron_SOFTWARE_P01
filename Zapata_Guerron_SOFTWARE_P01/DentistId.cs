using System;
using System.Collections.Generic;
using System.Text;

namespace Zapata_Guerron_SOFTWARE_P01
{
    public record DentistId
    {
        public static Dentist New() => new(Guid.NewGuid());
    }
}
