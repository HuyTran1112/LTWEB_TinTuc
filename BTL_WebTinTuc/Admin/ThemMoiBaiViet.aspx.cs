using System;
using System.Data;
using System.IO;

namespace BTL_WebTinTuc.Admin
{
    public partial class ThemMoiBaiViet : System.Web.UI.Page
    {
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra quyền: chỉ QTV và NhaBao được đăng bài
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenVietBai())
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
                LoadChuyenMuc();
        }

        // Nạp danh sách chuyên mục (Proc: sp_DS_ChuyenMuc)
        private void LoadChuyenMuc()
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            ddl_ChuyenMuc.DataSource = ds;
            ddl_ChuyenMuc.DataTextField = "TenChuyenMuc";
            ddl_ChuyenMuc.DataValueField = "MaChuyenMuc";
            ddl_ChuyenMuc.DataBind();
        }

        // Lưu ảnh (nếu có) và gọi proc sp_Them_BaiViet
        protected void btn_LuuBaiViet_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            string duongDanAnh = "";

            if (ful_AnhDaiDien.HasFile)
            {
                string thuMuc = Server.MapPath("~/AnhBaiViet/");
                if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);

                // Tách tên + đuôi file, ghép thời gian để không bị trùng tên ảnh cũ
                string tenGoc = Path.GetFileNameWithoutExtension(ful_AnhDaiDien.FileName);
                string duoi = Path.GetExtension(ful_AnhDaiDien.FileName);
                string tenMoi = tenGoc + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + duoi;

                ful_AnhDaiDien.SaveAs(thuMuc + tenMoi);
                duongDanAnh = "AnhBaiViet/" + tenMoi;
            }

            // Đóng gói dữ liệu vào đối tượng BaiViet
            BaiViet bv = new BaiViet();
            bv.TieuDe = txt_TieuDe.Text.Trim();
            bv.TomTat = txt_TomTat.Text.Trim();
            bv.NoiDung = ftb_NoiDung.Text;
            bv.AnhDaiDien = duongDanAnh;
            bv.MaChuyenMuc = Convert.ToInt32(ddl_ChuyenMuc.SelectedValue);
            bv.MaTacGia = nd.MaTaiKhoan;

            daoBV.Them_BaiViet(bv);
            Response.Redirect("QuanLyBaiViet.aspx");
        }
    }
}
