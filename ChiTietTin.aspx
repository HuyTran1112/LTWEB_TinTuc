<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietTin.aspx.cs" Inherits="BTL_WebTinTuc.ChiTietTin" %>
<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server">
    <style type="text/css">
        .meta { color: #666; font-size: 13px; margin: 8px 0 16px 0; }
        .thumb { max-width: 100%; height: auto; margin-bottom: 16px; border-radius: 4px; }
        .content { line-height: 1.7; font-size: 15px; }
    </style>
</asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <a href="TrangChu.aspx">&laquo; Quay về trang chủ</a>
    <h1><asp:Label ID="lb_TieuDe" runat="server"></asp:Label></h1>
    <div class="meta">
        Chuyên mục: <asp:Label ID="lb_ChuyenMuc" runat="server"></asp:Label> |
        Tác giả: <asp:Label ID="lb_TacGia" runat="server"></asp:Label> |
        Ngày đăng: <asp:Label ID="lb_NgayDang" runat="server"></asp:Label>
    </div>
    <p><b><asp:Label ID="lb_TomTat" runat="server"></asp:Label></b></p>
    <asp:Image ID="img_AnhDaiDien" runat="server" CssClass="thumb" />
    <div class="content">
        <asp:Literal ID="lit_NoiDung" runat="server"></asp:Literal>
    </div>
</asp:Content>
