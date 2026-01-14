using System;

namespace QuảnLiGaraOTO.DTO
{
    public class Car
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; }
        public string Model { get; set; }

        // Added properties required by DAL/BLL/UI
        public string Brand { get; set; }
        public string Color { get; set; }

        public int CustomerId { get; set; }
    }
}