using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuảnLiGaraOTO.DAL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO.BLL
{
    public class InventoryBLL
    {
        private DataTable _table;
        public void Load() { _table = InventoryDAL.GetAll(); _table.PrimaryKey = new[] { _table.Columns["Id"] }; }

        public IEnumerable<InventoryItem> Search(string term)
        {
            if (_table == null) Load();
            term = (term ?? string.Empty).ToLower();
            return _table.AsEnumerable()
                .Where(r => r.Field<string>("PartName")?.ToLower().Contains(term) == true)
                .Select(r => new InventoryItem
                {
                    Id = r.Field<int>("Id"),
                    PartName = r.Field<string>("PartName"),
                    Quantity = r.Field<int>("Quantity"),
                    UnitPrice = r.Field<decimal>("UnitPrice")
                });
        }

        public void Add(InventoryItem it)
        {
            if (_table == null) Load();
            var row = _table.NewRow();
            row["PartName"] = it.PartName ?? string.Empty;
            row["Quantity"] = it.Quantity;
            row["UnitPrice"] = it.UnitPrice;
            _table.Rows.Add(row);
        }

        public void Update(InventoryItem it)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(it.Id);
            if (row == null) return;
            row["PartName"] = it.PartName ?? string.Empty;
            row["Quantity"] = it.Quantity;
            row["UnitPrice"] = it.UnitPrice;
        }

        public void Delete(int id) { if (_table == null) Load(); var row = _table.Rows.Find(id); row?.Delete(); }
        public void SaveChanges() { if (_table == null) return; var changes = _table.GetChanges(); InventoryDAL.UpdateChanges(changes); _table.AcceptChanges(); }
        public DataTable GetTable() { if (_table == null) Load(); return _table; }
    }
}
