using System;
using System.Collections.Generic;
using System.Text;

namespace Zapata_Guerron_SOFTWARE_P01
{
    public record PatientId
    {
        public static Patient New() => new(Guid.NewGuid());
    }
}
