namespace ML
{
    public class Activo
    {
        public int Id { get; set; }
        public string? AssetCode { get; set; }
        public string? SerialNumber { get; set; }
        public Catalogos.General? Category { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public Catalogos.General? OwnershipType { get; set; }
        public Proveedor? Supplier { get; set; }
        public Catalogos.General? Status { get; set; }
        public Catalogos.General? CurrentLocatrion { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime RentalEndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
