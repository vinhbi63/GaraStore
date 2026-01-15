using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class CarDto
    {
        public int CarId { get; set; }

        public string LicensePlate { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;
    }
}
