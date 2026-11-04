namespace VMS_Aideed_Hossain.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    namespace VMS.Models
    {
        public enum VehicleType
        {
            Truck,
            Sedan,
            Van,
            SUV,
            Coupe
        }

        public class Vehicle
        {
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Make { get; set; } = string.Empty;

            [Required]
            public VehicleType Type { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime PurchaseDate { get; set; }

            [Required]
            [Range(1990, 2027)]
            public int Year { get; set; }

            [Required]
            [Range(typeof(decimal), "1", "500000")]
            [DataType(DataType.Currency)]
            public decimal Price { get; set; }
        }
    }
}
