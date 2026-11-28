using System;
using System.Web.UI.WebControls;

public partial class QuanLi_ChuyenMuc : BasePage
{
    private DAO_CHUYEN_MUC dao = new DAO_CHUYEN_MUC();

    /// <summary>Mã chuyên mục đang sửa; null nghĩa là đang ở chế độ thêm mới.</summary>
    private int? MaDangSua
    {
        get { return ViewState["MaDangSua"] == null ? null : (int?)ViewState["MaDangSua"]; }
        set { ViewState["MaDangSua"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        YeuCauVaiTro(TaiKhoan.VT_QTV);
        if (!IsPostBack) BindGrid();
    }

    private void BindGrid()
    {
        gvChuyenMuc.DataSource = dao.LayDanhSach(false);
        gvChuyenMuc.DataBind();
    }

    private void DatLaiForm()
    {
        MaDangSua = null;
        txtTenCM.Text = "";
        txtMoTa.Text = "";
        txtThuTu.Text = "0";
        chkHienThi.Checked = true;
        lblCheDo.Text = "Thêm chuyên mục mới";
        btnLuu.Text = "Thêm mới";
    }

    protected void btnLuu_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        ChuyenMuc cm = new ChuyenMuc();
        cm.TenCM = txtTenCM.Text.Trim();
        cm.MoTa = txtMoTa.Text.Trim();
        cm.ThuTu = string.IsNullOrWhiteSpace(txtThuTu.Text) ? 0 : int.Parse(txtThuTu.Text.Trim());
        cm.HienThi = chkHienThi.Checked;

        int kq;
        if (MaDangSua.HasValue)
        {
            cm.MaCM = MaDangSua.Value;
            kq = dao.Sua(cm);
        }
        else
        {
            kq = dao.Them(cm);
        }

        if (kq == -1)
        {
            HienThongBao(lblThongBao, "Tên chuyên mục đã tồn tại.", false);
            return;
        }
        if (kq <= 0)
        {
            HienThongBao(lblThongBao, "Không lưu được chuyên mục.", false);
            return;
        }

        HienThongBao(lblThongBao, MaDangSua.HasValue ? "Đã cập nhật chuyên mục." : "Đã thêm chuyên mục.", true);
        DatLaiForm();
        BindGrid();
    }

    protected void btnHuy_Click(object sender, EventArgs e)
    {
        DatLaiForm();
    }

    protected void gvChuyenMuc_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "Sua" && e.CommandName != "Xoa") return;

        int maCM;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out maCM)) return;

        if (e.CommandName == "Sua")
        {
            ChuyenMuc cm = dao.LayTheoMa(maCM);
            if (cm == null) return;
            MaDangSua = cm.MaCM;
            txtTenCM.Text = cm.TenCM;
            txtMoTa.Text = cm.MoTa;
            txtThuTu.Text = cm.ThuTu.ToString();
            chkHienThi.Checked = cm.HienThi;
            lblCheDo.Text = "Sửa chuyên mục #" + cm.MaCM;
            btnLuu.Text = "Cập nhật";
        }
        else
        {
            int kq = dao.Xoa(maCM);
            if (kq == -1)
                HienThongBao(lblThongBao, "Không thể xóa: vẫn còn bài viết thuộc chuyên mục này.", false);
            else if (kq > 0)
            {
                HienThongBao(lblThongBao, "Đã xóa chuyên mục.", true);
                if (MaDangSua == maCM) DatLaiForm();
                BindGrid();
            }
        }
    }
}
