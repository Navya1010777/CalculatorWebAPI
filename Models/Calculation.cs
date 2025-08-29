using System.ComponentModel.DataAnnotations;

namespace CalculatorWebAPI.Models
{
    public class Calculation
    {
        [Key]
        public int Id { get; set; }
        public double Num1 { get; set; }
        public double Num2 { get; set; }
        public string Operation { get; set; } = "+";
        public double Result { get; set; } = 0;
    }
}
