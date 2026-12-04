namespace BilliardsClub.DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = "Đồ uống";
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        public bool CoTruTonKho => LoaiDV != "Phụ kiện";

        public string HienThiMenu => CoTruTonKho
            ? $"{TenDV} — {DonGia:N0}đ (Tồn: {TonKho})"
            : $"{TenDV} — {DonGia:N0}đ (Phụ kiện)";

        public override string ToString() => HienThiMenu;
    }
}
