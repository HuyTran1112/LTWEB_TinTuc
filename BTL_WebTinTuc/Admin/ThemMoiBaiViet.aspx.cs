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

            // 1. Lấy dữ liệu từ các control trên form
            string tieude = txt_TieuDe.Text.Trim();                 // lấy dữ liệu từ textbox
            string tomtat = txt_TomTat.Text.Trim();                 // lấy dữ liệu từ textbox
            int maChuyenMuc = Convert.ToInt32(ddl_ChuyenMuc.SelectedValue); // lấy dữ liệu từ dropdownlist
            string noidung = ftb_NoiDung.Text;                      // lấy dữ liệu từ freetextbox
            string anhDaiDien = "";

            /*
                Đường dẫn tới ảnh trong thư mục web:
                1. Thêm bài viết trước để lấy MaBaiViet tự tăng (vd: 2 -> "02")
                2. Tách phần mở rộng (.jpg, .png...) + lấy thời gian thực + tên tác giả (bỏ dấu)
                3. Ghép thành: ddMMyy_HHmmss_TenTacGia_MaBaiViet.duoi (vd: 261226_202234_NguyenVanA_02.jpg)
                4. FileUpload.SaveAs(đường dẫn thư mục + tên file mới)
                5. Cập nhật đường dẫn ảnh vào CSDL
            */
            try
            {
                // Đẩy thông tin bài viết vào database trước để lấy MaBaiViet vừa sinh
                BaiViet bv = new BaiViet();
                bv.TieuDe = tieude;
                bv.TomTat = tomtat;
                bv.NoiDung = noidung;
                bv.AnhDaiDien = anhDaiDien;
                bv.MaChuyenMuc = maChuyenMuc;
                bv.MaTacGia = nd.MaTaiKhoan;

                int maBaiVietMoi = daoBV.Them_BaiViet(bv); // proc sp_Them_BaiViet trả về MaBaiVietMoi

                // Nếu có chọn file ảnh thì đổi tên rồi lưu vào thư mục AnhBaiViet/
                if (ful_AnhDaiDien.HasFile && maBaiVietMoi > 0)
                {
                    string strPath = Server.MapPath("~\\") + "AnhBaiViet/"; // nếu thư mục của bạn là "anhbaiviett" thì đổi đúng chữ này
                    if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);

                    string tenfile = ful_AnhDaiDien.FileName;                          // lấy tên file gốc từ FileUpload
                    string morong = System.IO.Path.GetExtension(tenfile);              // tách phần mở rộng (.jpg, .png, .jpeg...)
                    string tenTacGia = ChuanHoaTenFile(nd.HoTen);                      // bỏ dấu + khoảng trắng (vd: NguyenVanA)
                    string maBV = maBaiVietMoi.ToString("D2");                         // định dạng 2 chữ số (vd: 2 -> 02)

                    DateTime dt = DateTime.Now;                                        // lấy thời gian hiện tại
                    string strdt = dt.ToString("ddMMyy_HHmmss");                       // định dạng ngày tháng năm_giờ phút giây

                    string tenMoi = DateTime.Now.ToString("ddMMyy_HHmmss") + "_" + ChuanHoaTenFile(nd.HoTen) + "_" + maBaiVietMoi.ToString("D2") + Path.GetExtension(ful_AnhDaiDien.FileName);

                    ful_AnhDaiDien.SaveAs(strPath + tenMoi);                           // lưu file vào thư mục web
                    anhDaiDien = "AnhBaiViet/" + tenMoi;                               // gán đường dẫn ảnh

                    daoBV.CapNhat_AnhBaiViet(maBaiVietMoi, anhDaiDien);                // cập nhật đường dẫn ảnh vào CSDL
                    
                }

                lb_ThongBao.Text = "Đã thêm mới bài viết thành công!";
                txt_TieuDe.Text = "";
                txt_TomTat.Text = "";
                ftb_NoiDung.Text = "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

            Response.Redirect("QuanLyBaiViet.aspx"); // chuyển hướng sang trang quản lý bài viết
        }

        // Chuyển họ tên tiếng Việt thành không dấu, không khoảng trắng (vd: "Nguyễn Văn A" -> "NguyenVanA")
        private string ChuanHoaTenFile(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "TacGia";
            string normalized = hoTen.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char c in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            string khongDau = sb.ToString().Replace('đ', 'd').Replace('Đ', 'D');
            return System.Text.RegularExpressions.Regex.Replace(khongDau, @"[^a-zA-Z0-9]", "");
        }


    }
}
