using System.IO;

namespace BikeDrive.WPF.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Discount { get; set; }
        public int StockQty { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }

        public int CategoryId { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public int UnitId { get; set; }

        public string CategoryName { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public string UnitName { get; set; }

        public string ImagePath
        {
            get
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(Photo))
                        return "pack://application:,,,/Resources/picture.png";

                    // Загружаем как ресурс сборки, как логотип
                    return $"pack://application:,,,/Resources/{Photo}";
                }
                catch
                {
                    return "pack://application:,,,/Resources/picture.png";
                }
            }
        }
    }
}