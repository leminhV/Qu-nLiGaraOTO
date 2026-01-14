using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuảnLiGaraOTO.DAL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO.BLL
{
    public class CarBLL
    {
        private DataTable _table;
        public void Load() { _table = CarDAL.GetAll(); _table.PrimaryKey = new[] { _table.Columns["Id"] }; }
        public IEnumerable<Car> Search(string term)
        {
            if (_table == null) Load();
            term = (term ?? string.Empty).ToLower();
            return _table.AsEnumerable()
                .Where(r => r.Field<string>("LicensePlate")?.ToLower().Contains(term) == true
                         || r.Field<string>("Model")?.ToLower().Contains(term) == true)
                .Select(r => new Car
                {
                    Id = r.Field<int>("Id"),
                    LicensePlate = r.Field<string>("LicensePlate"),
                    Model = r.Field<string>("Model"),
                    Brand = r.Table.Columns.Contains("Brand") ? r.Field<string>("Brand") : string.Empty,
                    Color = r.Table.Columns.Contains("Color") ? r.Field<string>("Color") : string.Empty,
                    // handle possible DBNull in CustomerId -> map to 0
                    CustomerId = (r.Table.Columns.Contains("CustomerId") && r.IsNull("CustomerId")) ? 0 : r.Field<int>("CustomerId")
                });
        }
        public void Add(Car c)
        {
            if (_table == null) Load();
            var row = _table.NewRow();

            // Hệ thống sẽ tự gán Id = -1 nhờ AutoIncrement ở DAL
            row["LicensePlate"] = c.LicensePlate ?? string.Empty;
            row["Model"] = c.Model ?? string.Empty;
            row["Brand"] = c.Brand ?? string.Empty;
            row["Color"] = c.Color ?? string.Empty;
            // If no customer selected (0), store DBNull so FK is not violated
            row["CustomerId"] = c.CustomerId == 0 ? (object)DBNull.Value : c.CustomerId;

            _table.Rows.Add(row);
        }
        public void Update(Car c)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(c.Id);
            if (row == null) return;
            row["LicensePlate"] = c.LicensePlate ?? string.Empty;
            row["Model"] = c.Model ?? string.Empty;
            row["Brand"] = c.Brand ?? string.Empty;
            row["Color"] = c.Color ?? string.Empty;
            // If no customer selected (0), set DBNull to avoid FK conflict
            row["CustomerId"] = c.CustomerId == 0 ? (object)DBNull.Value : c.CustomerId;
        }
        public void Delete(int id) { if (_table == null) Load(); var row = _table.Rows.Find(id); row?.Delete(); }
        public void SaveChanges() { if (_table == null) return; var changes = _table.GetChanges(); CarDAL.UpdateChanges(changes); _table.AcceptChanges(); }
        public DataTable GetTable() { if (_table == null) Load(); return _table; }
    }
}
