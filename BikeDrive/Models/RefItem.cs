namespace BikeDrive.WPF.Models
{
    public class RefItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString() => Name;
    }
}