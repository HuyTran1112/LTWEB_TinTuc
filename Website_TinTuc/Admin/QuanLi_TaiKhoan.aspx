<%@ Page Title="Quản lý tài khoản" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="QuanLi_TaiKhoan.aspx.cs" Inherits="QuanLi_TaiKhoan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box form" style="max-width:100%">
        <h2 class="sec">Quản lý tài khoản</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="summary" HeaderText="Danh sách các lỗi:" ValidationGroup="vgTao" />

        <asp:Panel ID="pnlTao" runat="server" DefaultButton="btnTao">
            <b>Tạo tài khoản mới</b>
            <div class="row"><label>Tên đăng nhập</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" MaxLength="30"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTen" runat="server" ControlToValidate="txtTenDangNhap" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tên đăng nhập không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revTen" runat="server" ControlToValidate="txtTenDangNhap" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="^\w{4,30}$" ErrorMessage="Tên đăng nhập gồm 4-30 ký tự chữ, số hoặc dấu gạch dưới."></asp:RegularExpressionValidator>
            </div>
            <div class="row"><label>Mật khẩu</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvMk" runat="server" ControlToValidate="txtMatKhau" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Mật khẩu không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revMk" runat="server" ControlToValidate="txtMatKhau" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="^.{6,50}$" ErrorMessage="Mật khẩu tối thiểu 6 ký tự."></asp:RegularExpressionValidator>
            </div>
            <div class="row"><label>Họ tên</label>
                <asp:TextBox ID="txtHoTen" runat="server" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" ControlToValidate="txtHoTen" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Họ tên không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <div class="row"><label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Email không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationGroup="vgTao" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Email không hợp lệ."></asp:RegularExpressionValidator>
            </div>
            <div class="row"><label>Vai trò</label>
                <asp:DropDownList ID="ddlVaiTroMoi" runat="server">
                    <asp:ListItem Value="NhaBao" Text="Nhà báo"></asp:ListItem>
                    <asp:ListItem Value="NguoiXem" Text="Người xem"></asp:ListItem>
                    <asp:ListItem Value="QTV" Text="Quản trị viên"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:Button ID="btnTao" runat="server" Text="Tạo tài khoản" CssClass="btn" ValidationGroup="vgTao" OnClick="btnTao_Click" />
        </asp:Panel>
        <br />

        <asp:Panel ID="pnlLoc" runat="server" DefaultButton="btnLoc">
            Vai trò:
            <asp:DropDownList ID="ddlVaiTro" runat="server">
                <asp:ListItem Value="" Text="-- Tất cả --"></asp:ListItem>
                <asp:ListItem Value="QTV" Text="Quản trị viên"></asp:ListItem>
                <asp:ListItem Value="NhaBao" Text="Nhà báo"></asp:ListItem>
                <asp:ListItem Value="NguoiXem" Text="Người xem"></asp:ListItem>
            </asp:DropDownList>
            Từ khóa: <asp:TextBox ID="txtTuKhoa" runat="server"></asp:TextBox>
            <asp:Button ID="btnLoc" runat="server" Text="Lọc" CssClass="btn" CausesValidation="false" OnClick="btnLoc_Click" />
        </asp:Panel>
        <br />

        <asp:GridView ID="gvTaiKhoan" runat="server" AutoGenerateColumns="false" DataKeyNames="MaTK" CssClass="grid" GridLines="None"
            AllowPaging="true" PageSize="10" EmptyDataText="Không có tài khoản nào."
            OnPageIndexChanging="gvTaiKhoan_PageIndexChanging" OnRowCommand="gvTaiKhoan_RowCommand">
            <PagerStyle CssClass="pager" />
            <Columns>
                <asp:BoundField DataField="MaTK" HeaderText="Mã" />
                <asp:BoundField DataField="TenDangNhap" HeaderText="Tên đăng nhập" />
                <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:TemplateField HeaderText="Vai trò">
                    <ItemTemplate><%#: TenVaiTro(Eval("VaiTro")) %></ItemTemplate>
                </asp:TemplateField>
                <asp:CheckBoxField DataField="HoatDong" HeaderText="Hoạt động" ReadOnly="true" />
                <asp:BoundField DataField="NgayTao" HeaderText="Ngày tạo" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" />
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkKhoa" runat="server" CommandName="Khoa" CommandArgument='<%# Eval("MaTK") %>' CausesValidation="false"
                            Visible='<%# Convert.ToBoolean(Eval("HoatDong")) %>' OnClientClick="return confirm('Khóa tài khoản này?');">Khóa</asp:LinkButton>
                        <asp:LinkButton ID="lnkMo" runat="server" CommandName="Mo" CommandArgument='<%# Eval("MaTK") %>' CausesValidation="false"
                            Visible='<%# !Convert.ToBoolean(Eval("HoatDong")) %>'>Mở khóa</asp:LinkButton>
                        <asp:LinkButton ID="lnkQTV" runat="server" CommandName="VT_QTV" CommandArgument='<%# Eval("MaTK") %>' CausesValidation="false"
                            Visible='<%# Convert.ToString(Eval("VaiTro")) != "QTV" %>'>→ QTV</asp:LinkButton>
                        <asp:LinkButton ID="lnkNhaBao" runat="server" CommandName="VT_NhaBao" CommandArgument='<%# Eval("MaTK") %>' CausesValidation="false"
                            Visible='<%# Convert.ToString(Eval("VaiTro")) != "NhaBao" %>'>→ Nhà báo</asp:LinkButton>
                        <asp:LinkButton ID="lnkNguoiXem" runat="server" CommandName="VT_NguoiXem" CommandArgument='<%# Eval("MaTK") %>' CausesValidation="false"
                            Visible='<%# Convert.ToString(Eval("VaiTro")) != "NguoiXem" %>'>→ Người xem</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
