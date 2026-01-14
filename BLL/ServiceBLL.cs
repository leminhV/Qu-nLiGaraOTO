using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuảnLiGaraOTO.DAL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO.BLL
{
    public class ServiceBLL
    {
        private DataTable _table;
        public void Load() { _table = ServiceDAL.GetAll(); _table.PrimaryKey = new[] { _table.Columns["Id"] }; }

        public IEnumerable<ServiceRecord> Search(string term)
        {
            if (_table == null) Load();
            term = (term ?? string.Empty).ToLower();
            return _table.AsEnumerable()
                .Where(r => r.Field<string>("Description")?.ToLower().Contains(term) == true)
                .Select(r => new ServiceRecord
                {
                    Id = r.Field<int>("Id"),
                    CarId = r.Field<int>("CarId"),
                    Description = r.Field<string>("Description"),
                    ServiceDate = r.Field<DateTime>("ServiceDate"),
                    Cost = r.Field<decimal>("Cost")
                });
        }

        public void Add(ServiceRecord s)
        {
            if (_table == null) Load();
            var row = _table.NewRow();
            row["CarId"] = s.CarId;
            row["Description"] = s.Description ?? string.Empty;
            row["ServiceDate"] = s.ServiceDate;
            row["Cost"] = s.Cost;
            _table.Rows.Add(row);
        }

        public void Update(ServiceRecord s)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(s.Id);
            if (row == null) return;
            row["CarId"] = s.CarId;
            row["Description"] = s.Description ?? string.Empty;
            row["ServiceDate"] = s.ServiceDate;
            row["Cost"] = s.Cost;
        }

        public void Delete(int id) { if (_table == null) Load(); var row = _table.Rows.Find(id); row?.Delete(); }
        public void SaveChanges() { if (_table == null) return; var changes = _table.GetChanges(); ServiceDAL.UpdateChanges(changes); _table.AcceptChanges(); }
        public DataTable GetTable() { if (_table == null) Load(); return _table; }
    }
}
