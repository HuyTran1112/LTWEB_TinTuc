<%@ Page Title="Quản lý bài viết" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Quanli_BaiViet.aspx.cs" Inherits="Quanli_BaiViet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box">
        <h2 class="sec">Quản lý bài viết</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>

        <asp:Panel ID="pnlLoc" runat="server" DefaultButton="btnLoc">
            Trạng thái:
            <asp:DropDownList ID="ddlTrangThai" runat="server">
                <asp:ListItem Value="" Text="-- Tất cả --"></asp:ListItem>
                <asp:ListItem Value="0" Text="Chờ duyệt"></asp:ListItem>
                <asp:ListItem Value="1" Text="Đã đăng"></asp:ListItem>
                <asp:ListItem Value="2" Text="Bị từ chối"></asp:ListItem>
            </asp:DropDownList>
            Tiêu đề: <asp:TextBox ID="txtTuKhoa" runat="server"></asp:TextBox>
            <asp:Button ID="btnLoc" runat="server" Text="Lọc" CssClass="btn" OnClick="btnLoc_Click" />
            <asp:HyperLink ID="hlThemMoi" runat="server" NavigateUrl="~/Admin/Themmoi_BaiViet.aspx" CssClass="btn" Text="+ Viết bài mới"></asp:HyperLink>
        </asp:Panel>
        <br />

        <asp:Panel ID="pnlTuChoi" runat="server" Visible="false" CssClass="box">
            <asp:Label ID="lblTuChoi" runat="server"></asp:Label><br />
            Lý do từ chối:
            <asp:TextBox ID="txtLyDo" runat="server" MaxLength="300" Width="60%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvLyDo" runat="server" ControlToValidate="txtLyDo" ValidationGroup="vgTuChoi" Display="Dynamic" CssClass="err-inline" ErrorMessage="Vui lòng nhập lý do từ chối."></asp:RequiredFieldValidator>
            <asp:Button ID="btnXacNhanTuChoi" runat="server" Text="Xác nhận từ chối" CssClass="btn" ValidationGroup="vgTuChoi" OnClick="btnXacNhanTuChoi_Click" />
            <asp:Button ID="btnHuyTuChoi" runat="server" Text="Hủy" CssClass="btn phu" CausesValidation="false" OnClick="btnHuyTuChoi_Click" />
        </asp:Panel>

        <asp:GridView ID="gvBaiViet" runat="server" AutoGenerateColumns="false" DataKeyNames="MaBV" CssClass="grid" GridLines="None"
            AllowPaging="true" PageSize="10" EmptyDataText="Không có bài viết nào."
            OnPageIndexChanging="gvBaiViet_PageIndexChanging" OnRowCommand="gvBaiViet_RowCommand">
            <PagerStyle CssClass="pager" />
            <Columns>
                <asp:BoundField DataField="MaBV" HeaderText="Mã" />
                <asp:TemplateField HeaderText="Tiêu đề">
                    <ItemTemplate>
                        <a href="<%# ResolveUrl("~/ChiTiet.aspx") %>?id=<%# Eval("MaBV") %>"><%#: Eval("TieuDe") %></a>
                        <%# TuChoiHtml(Eval("LyDoTuChoi")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenCM" HeaderText="Chuyên mục" />
                <asp:BoundField DataField="TenTacGia" HeaderText="Tác giả" />
                <asp:BoundField DataField="NgayTao" HeaderText="Ngày tạo" DataFormatString="{0:dd/MM/yyyy HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="LuotXem" HeaderText="Lượt xem" />
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <span class="tt tt<%# Eval("TrangThai") %>"><%# TenTrangThai(Eval("TrangThai")) %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlSua" runat="server" Text="Sửa" NavigateUrl='<%# "~/Admin/Sua_BaiViet.aspx?id=" + Eval("MaBV") %>'></asp:HyperLink>
                        <asp:LinkButton ID="lnkDuyet" runat="server" CommandName="Duyet" CommandArgument='<%# Eval("MaBV") %>' CausesValidation="false"
                            Visible='<%# CoTheDuyet && Convert.ToInt32(Eval("TrangThai")) != 1 %>'>Duyệt</asp:LinkButton>
                        <asp:LinkButton ID="lnkTuChoi" runat="server" CommandName="TuChoi" CommandArgument='<%# Eval("MaBV") %>' CausesValidation="false"
                            Visible='<%# CoTheDuyet && Convert.ToInt32(Eval("TrangThai")) != 2 %>'>Từ chối</asp:LinkButton>
                        <asp:LinkButton ID="lnkXoa" runat="server" CommandName="Xoa" CommandArgument='<%# Eval("MaBV") %>' CausesValidation="false"
                            OnClientClick="return confirm('Bạn có chắc muốn xóa bài viết này?');">Xóa</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
