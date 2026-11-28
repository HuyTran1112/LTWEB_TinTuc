using System;
using System.Data;
using System.Web;

public partial class Trangchu : BasePage
{
    private const int SO_BAI_MOI_TRANG = 8;
    private DAO_BAI_VIET daoBaiViet = new DAO_BAI_VIET();
    private DAO_CHUYEN_MUC daoChuyenMuc = new DAO_CHUYEN_MUC();

    private int? MaChuyenMuc
    {
        get
        {
            int v;
            return int.TryParse(Request.QueryString["cm"], out v) ? (int?)v : null;
        }
    }

    private string TuKhoa
    {
        get
        {
            string s = Request.QueryString["tukhoa"];
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }
    }

    private int TrangHienTai
    {
        get { return ViewState["Trang"] == null ? 0 : (int)ViewState["Trang"]; }
        set { ViewState["Trang"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        if (Request.QueryString["loi"] == "quyen")
            HienThongBao(lblThongBao, "Bạn không có quyền truy cập trang đó.", false);

        HienThiTieuDe();
        BindNoiBat();
        BindXemNhieu();
        BindBaiViet();
    }

    private void HienThiTieuDe()
    {
        if (MaChuyenMuc.HasValue)
        {
            ChuyenMuc cm = daoChuyenMuc.LayTheoMa(MaChuyenMuc.Value);
            ltTieuDe.Text = "Chuyên mục: " + HttpUtility.HtmlEncode(cm == null ? "(không tồn tại)" : cm.TenCM);
        }
        else if (TuKhoa != null)
            ltTieuDe.Text = "Kết quả tìm kiếm cho: " + HttpUtility.HtmlEncode(TuKhoa);
        else
            ltTieuDe.Text = "Tin mới nhất";
    }

    private void BindNoiBat()
    {
        // Chỉ hiển thị khối tin nổi bật ở trang chủ (không lọc chuyên mục / tìm kiếm)
        if (MaChuyenMuc.HasValue || TuKhoa != null) return;
        DataTable dt = daoBaiViet.NoiBat(3);
        rptNoiBat.DataSource = dt;
        rptNoiBat.DataBind();
        pnlNoiBat.Visible = dt.Rows.Count > 0;
    }

    private void BindXemNhieu()
    {
        rptXemNhieu.DataSource = daoBaiViet.XemNhieu(5);
        rptXemNhieu.DataBind();
    }

    private void BindBaiViet()
    {
        int tong = daoBaiViet.DemCongKhai(MaChuyenMuc, TuKhoa);
        int soTrang = (int)Math.Ceiling(tong / (double)SO_BAI_MOI_TRANG);
        if (TrangHienTai >= soTrang) TrangHienTai = Math.Max(0, soTrang - 1);

        DataTable dt = daoBaiViet.TimCongKhai(MaChuyenMuc, TuKhoa, TrangHienTai * SO_BAI_MOI_TRANG, SO_BAI_MOI_TRANG);
        rptBaiViet.DataSource = dt;
        rptBaiViet.DataBind();

        lblTrong.Visible = (dt.Rows.Count == 0);
        pnlPhanTrang.Visible = (soTrang > 1);
        lnkTruoc.Enabled = (TrangHienTai > 0);
        lnkSau.Enabled = (TrangHienTai < soTrang - 1);
        lblTrang.Text = string.Format("Trang {0}/{1}", TrangHienTai + 1, Math.Max(1, soTrang));
        pnlNoiBat.Visible = (TrangHienTai == 0 && rptNoiBat.Items.Count > 0);
    }

    protected void lnkTruoc_Click(object sender, EventArgs e)
    {
        TrangHienTai--;
        BindBaiViet();
    }

    protected void lnkSau_Click(object sender, EventArgs e)
    {
        TrangHienTai++;
        BindBaiViet();
    }
}
