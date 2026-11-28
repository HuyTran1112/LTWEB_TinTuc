<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Dang_ky.aspx.cs" Inherits="Dang_ky" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box form">
        <h2 class="sec">Đăng ký tài khoản người xem</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="summary" HeaderText="Danh sách các lỗi:" />

        <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnDangKy">
            <div class="row">
                <label>Tên đăng nhập</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" MaxLength="30"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tên đăng nhập không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revTenDangNhap" runat="server" ControlToValidate="txtTenDangNhap" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="^\w{4,30}$" ErrorMessage="Tên đăng nhập gồm 4-30 ký tự chữ, số hoặc dấu gạch dưới."></asp:RegularExpressionValidator>
            </div>
            <div class="row">
                <label>Mật khẩu</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvMatKhau" runat="server" ControlToValidate="txtMatKhau" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Mật khẩu không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revMatKhau" runat="server" ControlToValidate="txtMatKhau" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="^.{6,50}$" ErrorMessage="Mật khẩu tối thiểu 6 ký tự."></asp:RegularExpressionValidator>
            </div>
            <div class="row">
                <label>Nhập lại mật khẩu</label>
                <asp:TextBox ID="txtNhapLai" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvNhapLai" runat="server" ControlToValidate="txtNhapLai" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Nhập lại mật khẩu không được rỗng."></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvNhapLai" runat="server" ControlToValidate="txtNhapLai" ControlToCompare="txtMatKhau" Operator="Equal" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Mật khẩu gõ lại không khớp."></asp:CompareValidator>
            </div>
            <div class="row">
                <label>Họ tên</label>
                <asp:TextBox ID="txtHoTen" runat="server" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" ControlToValidate="txtHoTen" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Họ tên không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <div class="row">
                <label>Địa chỉ e-mail</label>
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Email không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Email không hợp lệ."></asp:RegularExpressionValidator>
            </div>
            <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" CssClass="btn" OnClick="btnDangKy_Click" />
        </asp:Panel>
    </div>
</asp:Content>
