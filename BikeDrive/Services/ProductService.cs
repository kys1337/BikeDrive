using System;
using System.Collections.Generic;
using BikeDrive.WPF.Data;
using BikeDrive.WPF.Models;
using System.Data.SqlClient;

namespace BikeDrive.WPF.Services
{
    public static class ProductService
    {
        public static List<Product> Load(string search, string sortBy)
        {
            var list = new List<Product>();
            var sql = @"SELECT p.id, p.article, p.name, p.price, p.discount, p.stock_qty,
                               p.description, p.photo,
                               p.category_id, p.manufacturer_id, p.supplier_id, p.unit_id,
                               c.name, m.name, s.name, u.name
                        FROM product p
                        JOIN category c     ON c.id = p.category_id
                        JOIN manufacturer m ON m.id = p.manufacturer_id
                        JOIN supplier s     ON s.id = p.supplier_id
                        JOIN unit u         ON u.id = p.unit_id";

            if (!string.IsNullOrWhiteSpace(search))
                sql += @" WHERE p.name LIKE @q OR p.description LIKE @q OR p.article LIKE @q
                          OR c.name LIKE @q OR m.name LIKE @q";

            var allowed = new[] { "name", "price", "stock_qty" };
            if (Array.IndexOf(allowed, sortBy) < 0) sortBy = "name";
            sql += $" ORDER BY p.{sortBy}";

            using (var conn = Db.Open())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@q", $"%{search}%");

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        list.Add(new Product
                        {
                            Id = r.GetInt32(0),
                            Article = r.GetString(1),
                            Name = r.GetString(2),
                            Price = r.GetDecimal(3),
                            Discount = r.GetInt32(4),
                            StockQty = r.GetInt32(5),
                            Description = r.IsDBNull(6) ? null : r.GetString(6),
                            Photo = r.IsDBNull(7) ? null : r.GetString(7),
                            CategoryId = r.GetInt32(8),
                            ManufacturerId = r.GetInt32(9),
                            SupplierId = r.GetInt32(10),
                            UnitId = r.GetInt32(11),
                            CategoryName = r.GetString(12),
                            ManufacturerName = r.GetString(13),
                            SupplierName = r.GetString(14),
                            UnitName = r.GetString(15)
                        });
                    }
            }
            return list;
        }

        public static void Save(Product p)
        {
            using (var conn = Db.Open())
            {
                string sql = p.Id == 0
                    ? @"INSERT INTO product (article, name, price, discount, stock_qty, description, photo, category_id, manufacturer_id, supplier_id, unit_id)
                       VALUES (@a, @n, @pr, @d, @s, @ds, @ph, @c, @m, @su, @u)"
                    : @"UPDATE product SET article=@a, name=@n, price=@pr, discount=@d, stock_qty=@s, description=@ds, photo=@ph, category_id=@c, manufacturer_id=@m, supplier_id=@su, unit_id=@u WHERE id=@id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@a", p.Article);
                    cmd.Parameters.AddWithValue("@n", p.Name);
                    cmd.Parameters.AddWithValue("@pr", p.Price);
                    cmd.Parameters.AddWithValue("@d", p.Discount);
                    cmd.Parameters.AddWithValue("@s", p.StockQty);
                    cmd.Parameters.AddWithValue("@ds", (object)p.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ph", (object)p.Photo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@c", p.CategoryId);
                    cmd.Parameters.AddWithValue("@m", p.ManufacturerId);
                    cmd.Parameters.AddWithValue("@su", p.SupplierId);
                    cmd.Parameters.AddWithValue("@u", p.UnitId);
                    if (p.Id != 0) cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void Delete(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand("DELETE FROM product WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<RefItem> LoadRef(string table)
        {
            var allowed = new[] { "category", "manufacturer", "supplier", "unit" };
            if (Array.IndexOf(allowed, table) < 0) throw new ArgumentException("Недопустимый справочник");

            var list = new List<RefItem>();
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand($"SELECT id, name FROM {table} ORDER BY name", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new RefItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }
    }
}