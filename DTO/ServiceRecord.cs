using System;

namespace QuảnLiGaraOTO.DTO
{
    public class ServiceRecord
    {
        public int Id { get; set; }
        public int CarId { get; set; }            // Mã xe
        public string Description { get; set; }   // Nội dung sửa chữa
        public DateTime ServiceDate { get; set; } // Ngày sửa
        public decimal Cost { get; set; }         // Tổng tiền

        // --- BỔ SUNG DÒNG DƯỚI ĐÂY ĐỂ HẾT LỖI ---
        public string Status { get; set; }        // Trạng thái (Hoàn thành/Đang sửa)
    }
}