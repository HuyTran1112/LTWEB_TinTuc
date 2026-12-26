using System;
using System.Data;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc
{
    public partial class Site : System.Web.UI.MasterPage
    {
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();

        // Số lượng chuyên mục tối đa hiển thị trực tiếp trên thanh menu đỏ
        // (nếu DB có nhiều hơn số này, phần dư tự động đẩy vào DropDownList "Xem thêm")
        private const int SO_DANH_MUC_HIENTHI = 7;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiTrangThaiDangNhap();
                LoadMenuChuyenMuc();

                // Giữ lại từ khóa trên ô tìm kiếm nếu đang ở trang kết quả
                if (!string.IsNullOrWhiteSpace(Request.QueryString["tk"]))
                {
                    txt_TimKiem.Text = Request.QueryString["tk"];
                }
            }
        }

        // Hiển thị trạng thái đăng nhập (không hiện tên quyền, đổi màu tên theo cấp quyền)
        private void HienThiTrangThaiDangNhap()
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd != null)
            {
                string mauTen = "#222222"; // NguoiXem (mặc định)
                if (nd.MaQuyen == 0 || nd.MaQuyen == 1)
                    mauTen = "#d93025"; // TongQTV / QTV: màu đỏ
                else if (nd.MaQuyen == 2)
                    mauTen = "#0055a5"; // NhaBao: màu xanh dương

                lb_Chao.Text = "Xin chào, <b style='color:" + mauTen + ";'>" + nd.HoTen + "</b>";
                hl_QuanLi.Visible = nd.CoQuyenVietBai();
                hl_DangNhap.Visible = false;
                lb_NganCach.Visible = false;
                hl_DangKy.Visible = false;
                lbn_DangXuat.Visible = true;
            }
            else
            {
                lb_Chao.Text = "";
                hl_QuanLi.Visible = false;
                hl_DangNhap.Visible = true;
                lb_NganCach.Visible = true;
                hl_DangKy.Visible = true;
                lbn_DangXuat.Visible = false;
            }
        }

        // Nạp danh mục từ DB (sp_DS_ChuyenMuc) lên menu đỏ + DropDownList Xem thêm
        private void LoadMenuChuyenMuc()
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                rpt_MenuChuyenMuc.DataSource = null;
                rpt_MenuChuyenMuc.DataBind();
                ddl_XemThem.Visible = false;
                return;
            }

            DataTable dtGoc = ds.Tables[0];
            DataTable dtHienThi = dtGoc.Clone(); // Bảng chứa các mục hiện thẳng trên thanh menu

            ddl_XemThem.Items.Clear();

            for (int i = 0; i < dtGoc.Rows.Count; i++)
            {
                if (i < SO_DANH_MUC_HIENTHI)
                {
                    dtHienThi.ImportRow(dtGoc.Rows[i]);
                }
                else
                {
                    // Các mục dư cho vào DropDownList "Xem thêm"
                    string tenCM = dtGoc.Rows[i]["TenChuyenMuc"].ToString();
                    string maCM = dtGoc.Rows[i]["MaChuyenMuc"].ToString();
                    ddl_XemThem.Items.Add(new ListItem(tenCM, maCM));
                }
            }

            rpt_MenuChuyenMuc.DataSource = dtHienThi;
            rpt_MenuChuyenMuc.DataBind();

            // Chỉ hiện ô "Xem thêm" khi thực sự còn danh mục ở đằng sau
            if (ddl_XemThem.Items.Count > 0)
            {
                ddl_XemThem.Items.Insert(0, new ListItem("Xem thêm ▾", "0"));
                ddl_XemThem.Visible = true;
            }
            else
            {
                ddl_XemThem.Visible = false;
            }
        }

        // Bấm icon nhà -> về Trang chủ
        protected void ibn_Home_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Response.Redirect("~/TrangChu.aspx");
        }

        // Bấm nút Tìm ở giữa Header -> chuyển sang TrangChu với từ khóa
        protected void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_TimKiem.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
                Response.Redirect("~/TrangChu.aspx?tk=" + Server.UrlEncode(tuKhoa));
            else
                Response.Redirect("~/TrangChu.aspx");
        }

        // Chọn 1 danh mục trong DropDownList "Xem thêm"
        protected void ddl_XemThem_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maCM = ddl_XemThem.SelectedValue;
            if (maCM != "0")
            {
                Response.Redirect("~/TrangChu.aspx?cm=" + maCM);
            }
        }

        // Đăng xuất ngay trên Header
        protected void lbn_DangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/TrangChu.aspx");
        }
    }
}
