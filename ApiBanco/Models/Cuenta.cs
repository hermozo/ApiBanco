namespace ApiBanco.Models
{
    public class Cuenta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal Saldo { get; set; }
    }
}
