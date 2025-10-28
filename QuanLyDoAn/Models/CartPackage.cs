namespace QuanLyDoAn.Models
{
    public class CartPackage : BaseEntity
    {
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int Quantity { get; set; }
        
        public virtual Cart Cart { get; set; }
        public virtual Package Package { get; set; }
    }
}