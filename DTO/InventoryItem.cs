using System;

namespace QuảnLiGaraOTO.DTO
{
    public class InventoryItem
    {
        public int Id { get; set; }
        public string PartName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}