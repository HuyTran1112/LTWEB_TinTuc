<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="BTL_WebTinTuc.DangNhap" %>
<head runat="server">
    <meta charset="utf-8" />
    <title>Đăng nhập</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; background: #f4f6f9; }
        .box { width: 380px; margin: 60px auto; background: #fff; padding: 24px; border: 1px solid #d0d7de; border-radius: 6px; }
        .row { margin-bottom: 12px; }
        .err { color: red; font-size: 12px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <h2 style="width: 369px">ĐĂNG NHẬP HỆ THỐNG</h2>

            <div class="row">
                Tên đăng nhập:<br />
                <asp:TextBox ID="txt_TenDangNhap" runat="server" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_TenDangNhap" runat="server"
                    ControlToValidate="txt_TenDangNhap"
                    ErrorMessage="Không được bỏ trống tên đăng nhập"
                    CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                Mật khẩu:<br />
                <asp:TextBox ID="txt_MatKhau" runat="server" TextMode="Password" Width="100%"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_MatKhau" runat="server"
                    ControlToValidate="txt_MatKhau"
                    ErrorMessage="Không được bỏ trống mật khẩu"
                    CssClass="err" Display="Dynamic" />
            </div>

            <div class="row">
                <asp:Button ID="btn_DangNhap" runat="server" Text="Đăng nhập" OnClick="btn_DangNhap_Click" />
                &nbsp;<a href="DangKy.aspx">Đăng ký tài khoản mới</a>
            </div>

            <asp:Label ID="lb_ThongBao" runat="server" CssClass="err"></asp:Label>
        </div>
    </form>
</body>
