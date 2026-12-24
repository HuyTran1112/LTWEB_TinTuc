<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuanLyBaiViet.aspx.cs" Inherits="BTL_WebTinTuc.Admin.QuanLyBaiViet" %>
<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server">
    <style type="text/css">
        .admin-nav { background: #eef3f8; padding: 10px; border-radius: 4px; margin-bottom: 14px; }
        .admin-nav a { margin-right: 14px; color: #0055a5; text-decoration: none; font-weight: bold; }
    </style>
</asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <div class="admin-nav">
        <a href="../TrangChu.aspx">Xem trang chủ</a>
        <a href="QuanLyBaiViet.aspx">Quản lý bài viết</a>
        <a href="ThemMoiBaiViet.aspx">+ Thêm bài viết</a>
        <asp:HyperLink ID="hl_ChuyenMuc" runat="server" NavigateUrl="~/Admin/QuanLyChuyenMuc.aspx">Quản lý chuyên mục</asp:HyperLink>
        <asp:HyperLink ID="hl_TaiKhoan" runat="server" NavigateUrl="~/Admin/QuanLyTaiKhoan.aspx">Quản lý tài khoản &amp; phân quyền</asp:HyperLink>
    </div>

    <h2>DANH SÁCH BÀI VIẾT</h2>
    <asp:Label ID="lb_NguoiDung" runat="server"></asp:Label><br /><br />

    Lọc theo chuyên mục:
    <asp:DropDownList ID="ddl_ChuyenMuc" runat="server" AutoPostBack="true"
        OnSelectedIndexChanged="ddl_ChuyenMuc_SelectedIndexChanged"></asp:DropDownList>
    <br /><br />

    <asp:GridView ID="dgv_BaiViet" runat="server" AutoGenerateColumns="False" DataKeyNames="MaBaiViet"
        CellPadding="6" GridLines="Both" Width="100%"
        OnRowDeleting="dgv_BaiViet_RowDeleting" OnRowEditing="dgv_BaiViet_RowEditing">
        <HeaderStyle BackColor="#0055a5" ForeColor="White" Font-Bold="true" />
        <Columns>
            <asp:BoundField DataField="MaBaiViet" HeaderText="Mã" />
            <asp:BoundField DataField="TieuDe" HeaderText="Tiêu đề" />
            <asp:BoundField DataField="TenChuyenMuc" HeaderText="Chuyên mục" />
            <asp:BoundField DataField="TenTacGia" HeaderText="Tác giả" />
            <asp:BoundField DataField="NgayDang" HeaderText="Ngày đăng" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:ImageField DataImageUrlField="AnhDaiDien" DataImageUrlFormatString="../{0}" HeaderText="Ảnh">
                <ControlStyle Width="80px" Height="50px" />
            </asp:ImageField>
            <asp:CommandField ShowEditButton="True" EditText="Sửa" HeaderText="Sửa" />
            <asp:CommandField ShowDeleteButton="True" DeleteText="Xóa" HeaderText="Xóa" />
        </Columns>
    </asp:GridView>
</asp:Content>
