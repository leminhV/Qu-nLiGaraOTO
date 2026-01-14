using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuảnLiGaraOTO.DAL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO.BLL
{
    public class CustomerBLL
    {
        private DataTable _table;

        public void Load()
        {
            _table = CustomerDAL.GetAll();
            _table.PrimaryKey = new[] { _table.Columns["Id"] };
        }

        public IEnumerable<Customer> Search(string term)
        {
            if (_table == null) Load();
            term = (term ?? string.Empty).ToLower();
            return _table.AsEnumerable()
                .Where(r => r.Field<string>("Name")?.ToLower().Contains(term) == true
                         || r.Field<string>("Phone")?.ToLower().Contains(term) == true)
                .Select(r => new Customer
                {
                    Id = r.Field<int>("Id"),
                    Name = r.Field<string>("Name"),
                    Phone = r.Field<string>("Phone"),
                    Address = r.Field<string>("Address")
                });
        }

        public void Add(Customer c)
        {
            if (_table == null) Load();
            var row = _table.NewRow();

            // Không gán row["Id"], hệ thống sẽ tự sinh ID tạm (ví dụ: -1)
            row["Name"] = c.Name ?? string.Empty;
            row["Phone"] = c.Phone ?? string.Empty;
            row["Address"] = c.Address ?? string.Empty;

            _table.Rows.Add(row);
        }

        public void Update(Customer c)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(c.Id);
            if (row == null) return;
            row["Name"] = c.Name ?? string.Empty;
            row["Phone"] = c.Phone ?? string.Empty;
            row["Address"] = c.Address ?? string.Empty;
        }

        public void Delete(int id)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(id);
            row?.Delete();
        }

        public void SaveChanges()
        {
            if (_table == null) return;
            var changes = _table.GetChanges();
            CustomerDAL.UpdateChanges(changes);
            _table.AcceptChanges();
        }

        public DataTable GetTable() { if (_table == null) Load(); return _table; }
    }
}
