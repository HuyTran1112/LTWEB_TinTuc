<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="QuanLyChuyenMuc.aspx.cs" Inherits="BTL_WebTinTuc.Admin.QuanLyChuyenMuc" %>
<%@ Register assembly="FreeTextBox" namespace="FreeTextBoxControls" tagprefix="FTB" %>

<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server"></asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <a href="QuanLyBaiViet.aspx">&laquo; Quay lại quản lý bài viết</a>
    <h2>QUẢN LÝ CHUYÊN MỤC</h2>

    Tên chuyên mục:
    <asp:TextBox ID="txt_TenChuyenMuc" runat="server" Width="220px"></asp:TextBox>
    &nbsp;Mô tả:
    <asp:TextBox ID="txt_MoTa" runat="server" Width="280px"></asp:TextBox>
    &nbsp;<asp:Button ID="btn_ThemChuyenMuc" runat="server" Text="Thêm mới" OnClick="btn_ThemChuyenMuc_Click" />
    <br />
    <asp:Label ID="lb_ThongBao" runat="server" ForeColor="Blue"></asp:Label>
    <br /><br />

    <asp:GridView ID="dgv_ChuyenMuc" runat="server" AutoGenerateColumns="False" DataKeyNames="MaChuyenMuc"
        CellPadding="6" GridLines="Both" OnRowDeleting="dgv_ChuyenMuc_RowDeleting">
        <HeaderStyle BackColor="#0055a5" ForeColor="White" Font-Bold="true" />
        <Columns>
            <asp:BoundField DataField="MaChuyenMuc" HeaderText="Mã" />
            <asp:BoundField DataField="TenChuyenMuc" HeaderText="Tên chuyên mục" />
            <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
            <asp:CommandField ShowDeleteButton="True" DeleteText="Xóa" HeaderText="Xóa" />
        </Columns>
    </asp:GridView>
</asp:Content>
