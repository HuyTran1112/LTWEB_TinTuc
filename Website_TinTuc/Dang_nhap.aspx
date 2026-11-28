<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Dang_nhap.aspx.cs" Inherits="Dang_nhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box form">
        <h2 class="sec">Đăng nhập</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="summary" HeaderText="Vui lòng kiểm tra lại:" />

        <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnDangNhap">
            <div class="row">
                <label for="<%= txtTenDangNhap.ClientID %>">Tên đăng nhập</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tên đăng nhập không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <div class="row">
                <label for="<%= txtMatKhau.ClientID %>">Mật khẩu</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvMatKhau" runat="server" ControlToValidate="txtMatKhau" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Mật khẩu không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn" OnClick="btnDangNhap_Click" />
            &nbsp;Chưa có tài khoản? <asp:HyperLink ID="hlDangKy" runat="server" NavigateUrl="~/Dang_ky.aspx" Text="Đăng ký"></asp:HyperLink>
        </asp:Panel>
    </div>
</asp:Content>
