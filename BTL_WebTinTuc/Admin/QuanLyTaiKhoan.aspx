<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="QuanLyTaiKhoan.aspx.cs" Inherits="BTL_WebTinTuc.Admin.QuanLyTaiKhoan" %>
<%@ Register assembly="FreeTextBox" namespace="FreeTextBoxControls" tagprefix="FTB" %>

<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server"></asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <a href="QuanLyBaiViet.aspx">&laquo; Quay lại quản lý bài viết</a>
    <h2>QUẢN LÝ TÀI KHOẢN &amp; PHÂN QUYỀN</h2>

    <fieldset style="margin-bottom: 16px; padding: 12px;">
        <legend><b>Tạo tài khoản mới &amp; Gán quyền</b></legend>
        Tên ĐN: <asp:TextBox ID="txt_TenDangNhap" runat="server" Width="120px"></asp:TextBox>
        &nbsp;Mật khẩu: <asp:TextBox ID="txt_MatKhau" runat="server" TextMode="Password" Width="110px"></asp:TextBox>
        &nbsp;Họ tên: <asp:TextBox ID="txt_HoTen" runat="server" Width="140px"></asp:TextBox>
        &nbsp;Email: <asp:TextBox ID="txt_Email" runat="server" Width="150px"></asp:TextBox>
        &nbsp;Quyền: <asp:DropDownList ID="ddl_Quyen" runat="server"></asp:DropDownList>
        &nbsp;<asp:Button ID="btn_TaoTaiKhoan" runat="server" Text="Tạo tài khoản" OnClick="btn_TaoTaiKhoan_Click" />
        <br />
        <asp:Label ID="lb_ThongBao" runat="server" ForeColor="Blue"></asp:Label>
    </fieldset>

    <asp:GridView ID="dgv_TaiKhoan" runat="server" AutoGenerateColumns="False" DataKeyNames="MaTaiKhoan"
        CellPadding="6" GridLines="Both" Width="100%"
        OnRowCommand="dgv_TaiKhoan_RowCommand">
        <HeaderStyle BackColor="#0055a5" ForeColor="White" Font-Bold="true" />
        <Columns>
            <asp:BoundField DataField="MaTaiKhoan" HeaderText="Mã" />
            <asp:BoundField DataField="TenDangNhap" HeaderText="Tên ĐN" />
            <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="TenQuyen" HeaderText="Quyền hiện tại" />

            <asp:TemplateField HeaderText="Cấp nhanh quyền">
                <ItemTemplate>
                    <asp:PlaceHolder ID="ph_DoiQuyen" runat="server"
                        Visible='<%# CoTheDoiQuyen(Eval("MaTaiKhoan"), Eval("MaQuyen")) %>'>
                        <asp:LinkButton ID="lbn_CapQTV" runat="server" CommandName="CapQTV"
                            CommandArgument='<%# Eval("MaTaiKhoan") %>'>QTV</asp:LinkButton> |
                        <asp:LinkButton ID="lbn_CapNhaBao" runat="server" CommandName="CapNhaBao"
                            CommandArgument='<%# Eval("MaTaiKhoan") %>'>NhaBao</asp:LinkButton> |
                        <asp:LinkButton ID="lbn_CapNguoiXem" runat="server" CommandName="CapNguoiXem"
                            CommandArgument='<%# Eval("MaTaiKhoan") %>'>NguoiXem</asp:LinkButton>
                    </asp:PlaceHolder>
                    <asp:Label ID="lb_KhoaQuyen" runat="server" ForeColor="#888"
                        Visible='<%# !CoTheDoiQuyen(Eval("MaTaiKhoan"), Eval("MaQuyen")) %>' Text="Không thể đổi"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Xóa">
                <ItemTemplate>
                    <asp:LinkButton ID="lbn_Xoa" runat="server" CommandName="XoaTaiKhoan"
                        CommandArgument='<%# Eval("MaTaiKhoan") %>'
                        Visible='<%# CoTheXoa(Eval("MaTaiKhoan"), Eval("MaQuyen")) %>'
                        OnClientClick="return confirm('Bạn có chắc muốn xóa tài khoản này không?');">Xóa</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
