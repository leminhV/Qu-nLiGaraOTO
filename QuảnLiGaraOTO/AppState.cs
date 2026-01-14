using System;
using System.Data;
using QuảnLiGaraOTO.BLL;

namespace QuảnLiGaraOTO
{
    public sealed class AppState
    {
        public static AppState Current { get; } = new AppState();

        private readonly CarBLL _carBLL = new CarBLL();
        private readonly CustomerBLL _customerBLL = new CustomerBLL();
        private readonly InventoryBLL _inventoryBLL = new InventoryBLL();
        private readonly ServiceBLL _serviceBLL = new ServiceBLL();
        private readonly ReportBLL _reportBLL = new ReportBLL();

        private AppState() { }

        public DataTable CarTable { get; private set; }
        public DataTable CustomerTable { get; private set; }
        public DataTable InventoryTable { get; private set; }
        public DataTable ServiceTable { get; private set; }
        public DataTable ReportTable { get; private set; }

        public event EventHandler CarsChanged;
        public event EventHandler CustomersChanged;
        public event EventHandler InventoryChanged;
        public event EventHandler ServicesChanged;
        public event EventHandler ReportChanged;

        public void RefreshCars()
        {
            _carBLL.Load();
            CarTable = _carBLL.GetTable();
            CarsChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshCustomers()
        {
            _customerBLL.Load();
            CustomerTable = _customerBLL.GetTable();
            CustomersChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshInventory()
        {
            _inventoryBLL.Load();
            InventoryTable = _inventoryBLL.GetTable();
            InventoryChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshServices()
        {
            _serviceBLL.Load();
            ServiceTable = _serviceBLL.GetTable();
            ServicesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshReport()
        {
            _reportBLL.Load();
            ReportTable = _reportBLL.GetTable();
            ReportChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshAll()
        {
            RefreshCars();
            RefreshCustomers();
            RefreshInventory();
            RefreshServices();
            RefreshReport();
        }
    }
}