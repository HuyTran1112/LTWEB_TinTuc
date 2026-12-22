<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="BTL_WebTinTuc.DangKy" %>
<head runat="server">
    <meta charset="utf-8" />
    <title>Đăng ký tài khoản</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; background: #f4f6f9; }
        .box { width: 440px; margin: 40px auto; background: #fff; padding: 24px; border: 1px solid #d0d7de; border-radius: 6px; }
        .row { margin-bottom: 12px; }
        .err { color: red; font-size: 12px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <h2>ĐĂNG KÝ TÀI KHOẢN (NGƯỜI XEM)</h2>

            <div class="row">
                Tên đăng nhập:<br />
                <asp:TextBox ID="txt_TenDangNhap" runat="server" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_TenDangNhap" runat="server"
                    ControlToValidate="txt_TenDangNhap" ErrorMessage="Tên đăng nhập không được rỗng"
                    CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                Mật khẩu:<br />
                <asp:TextBox ID="txt_MatKhau" runat="server" TextMode="Password" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_MatKhau" runat="server"
                    ControlToValidate="txt_MatKhau" ErrorMessage="Mật khẩu không được rỗng"
                    CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                Nhập lại mật khẩu:<br />
                <asp:TextBox ID="txt_NhapLaiMatKhau" runat="server" TextMode="Password" Width="100%"></asp:TextBox>
                <asp:CompareValidator ID="cv_NhapLaiMatKhau" runat="server"
                    ControlToValidate="txt_NhapLaiMatKhau" ControlToCompare="txt_MatKhau"
                    ErrorMessage="Mật khẩu nhập lại không khớp" CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                Họ tên:<br />
                <asp:TextBox ID="txt_HoTen" runat="server" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_HoTen" runat="server"
                    ControlToValidate="txt_HoTen" ErrorMessage="Họ tên không được rỗng"
                    CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                Email:<br />
                <asp:TextBox ID="txt_Email" runat="server" Width="100%"></asp:TextBox>
                <asp:RegularExpressionValidator ID="rev_Email" runat="server"
                    ControlToValidate="txt_Email"
                    ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                    ErrorMessage="Email không hợp lệ" CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                <asp:Button ID="btn_DangKy" runat="server" Text="Đăng ký" OnClick="btn_DangKy_Click" />
                &nbsp;<a href="DangNhap.aspx">Quay lại đăng nhập</a>
            </div>

            <asp:Label ID="lb_ThongBao" runat="server" ForeColor="Blue"></asp:Label>
        </div>
    </form>
</body>
