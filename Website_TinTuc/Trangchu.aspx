<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Trangchu.aspx.cs" Inherits="Trangchu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="layout">
        <main>
            <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>

            <asp:Panel ID="pnlNoiBat" runat="server" CssClass="box" Visible="false">
                <h2 class="sec">Tin nổi bật</h2>
                <div class="hero">
                    <asp:Repeater ID="rptNoiBat" runat="server">
                        <ItemTemplate>
                            <div class="hero-item">
                                <a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><img src="<%# Anh(Eval("AnhDaiDien")) %>" alt="" /></a>
                                <h3><a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><%#: Eval("TieuDe") %></a></h3>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>

            <h2 class="sec"><asp:Literal ID="ltTieuDe" runat="server"></asp:Literal></h2>

            <asp:Repeater ID="rptBaiViet" runat="server">
                <ItemTemplate>
                    <article class="card">
                        <a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><img class="thumb" src="<%# Anh(Eval("AnhDaiDien")) %>" alt="" /></a>
                        <div class="body">
                            <a class="cat" href="Trangchu.aspx?cm=<%# Eval("MaCM") %>"><%#: Eval("TenCM") %></a>
                            <h3><a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><%#: Eval("TieuDe") %></a></h3>
                            <p><%#: Eval("TomTat") %></p>
                            <div class="meta"><%#: Eval("TenTacGia") %> &middot; <%# Ngay(Eval("NgayDang")) %> &middot; <%# Eval("LuotXem") %> lượt xem</div>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Label ID="lblTrong" runat="server" CssClass="msg err" Visible="false" Text="Không có bài viết nào."></asp:Label>

            <asp:Panel ID="pnlPhanTrang" runat="server" CssClass="pager-box" Visible="false">
                <asp:LinkButton ID="lnkTruoc" runat="server" CausesValidation="false" OnClick="lnkTruoc_Click">&laquo; Trang trước</asp:LinkButton>
                <asp:Label ID="lblTrang" runat="server"></asp:Label>
                <asp:LinkButton ID="lnkSau" runat="server" CausesValidation="false" OnClick="lnkSau_Click">Trang sau &raquo;</asp:LinkButton>
            </asp:Panel>
        </main>

        <aside class="side">
            <div class="box">
                <h2 class="sec">Xem nhiều</h2>
                <ol>
                    <asp:Repeater ID="rptXemNhieu" runat="server">
                        <ItemTemplate>
                            <li><a href="ChiTiet.aspx?id=<%# Eval("MaBV") %>"><%#: Eval("TieuDe") %></a> <span class="meta">(<%# Eval("LuotXem") %>)</span></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ol>
            </div>
        </aside>
    </div>
</asp:Content>
