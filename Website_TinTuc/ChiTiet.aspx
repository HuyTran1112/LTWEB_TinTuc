<%@ Page Title="Chi tiết bài viết" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="ChiTiet.aspx.cs" Inherits="ChiTiet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="layout">
        <main>
            <asp:Panel ID="pnlKhongThay" runat="server" Visible="false" CssClass="msg err">
                Bài viết không tồn tại hoặc chưa được đăng. <asp:HyperLink ID="hlVeTrangChu" runat="server" NavigateUrl="~/Trangchu.aspx" Text="Về trang chủ"></asp:HyperLink>
            </asp:Panel>

            <asp:Panel ID="pnlBai" runat="server" CssClass="box article">
                <asp:Label ID="lblTrangThai" runat="server" Visible="false"></asp:Label>
                <asp:HyperLink ID="hlChuyenMuc" runat="server" CssClass="cat"></asp:HyperLink>
                <h1><asp:Literal ID="ltTieuDe" runat="server"></asp:Literal></h1>
                <div class="meta"><asp:Literal ID="ltMeta" runat="server"></asp:Literal></div>
                <p class="tomtat"><asp:Literal ID="ltTomTat" runat="server"></asp:Literal></p>
                <asp:Image ID="imgAnh" runat="server" CssClass="anh" Visible="false" AlternateText="" />
                <div class="noidung"><asp:Literal ID="ltNoiDung" runat="server"></asp:Literal></div>
            </asp:Panel>

            <asp:Panel ID="pnlBinhLuan" runat="server" CssClass="box">
                <h2 class="sec">Bình luận (<asp:Label ID="lblSoBL" runat="server" Text="0"></asp:Label>)</h2>

                <asp:Panel ID="pnlViet" runat="server" CssClass="form" Visible="false">
                    <asp:Panel ID="pnlFormBL" runat="server" DefaultButton="btnGui">
                        <asp:TextBox ID="txtBinhLuan" runat="server" TextMode="MultiLine" Rows="3" placeholder="Viết bình luận của bạn..."></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBinhLuan" runat="server" ControlToValidate="txtBinhLuan" Display="Dynamic" CssClass="err-inline" ErrorMessage="Vui lòng nhập nội dung bình luận."></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revBinhLuan" runat="server" ControlToValidate="txtBinhLuan" Display="Dynamic" CssClass="err-inline" ValidationExpression="^[\s\S]{0,1000}$" ErrorMessage="Bình luận tối đa 1000 ký tự."></asp:RegularExpressionValidator>
                        <div class="row"><asp:Button ID="btnGui" runat="server" Text="Gửi bình luận" CssClass="btn" OnClick="btnGui_Click" /></div>
                    </asp:Panel>
                </asp:Panel>
                <asp:Panel ID="pnlCanDangNhap" runat="server" Visible="false">
                    <asp:HyperLink ID="hlDangNhapBL" runat="server" Text="Đăng nhập"></asp:HyperLink> để bình luận.
                </asp:Panel>

                <asp:Repeater ID="rptBinhLuan" runat="server" OnItemCommand="rptBinhLuan_ItemCommand">
                    <ItemTemplate>
                        <div class="binhluan">
                            <span class="ten"><%#: Eval("HoTen") %></span>
                            <span class="meta">(<%#: TenVaiTro(Eval("VaiTro")) %>) &middot; <%# Ngay(Eval("NgayBL")) %></span>
                            <asp:LinkButton ID="lnkXoaBL" runat="server" CommandName="Xoa" CommandArgument='<%# Eval("MaBL") %>'
                                Visible='<%# CoTheXoaBinhLuan %>' CausesValidation="false"
                                OnClientClick="return confirm('Xóa bình luận này?');">Xóa</asp:LinkButton>
                            <div><%#: Eval("NoiDung") %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
        </main>

        <aside class="side">
            <div class="box">
                <h2 class="sec">Bài liên quan</h2>
                <ul>
                    <asp:Repeater ID="rptLienQuan" runat="server">
                        <ItemTemplate>
                            <li><a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><%#: Eval("TieuDe") %></a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </div>
        </aside>
    </div>
</asp:Content>
