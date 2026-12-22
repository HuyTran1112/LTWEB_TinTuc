<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="BTL_WebTinTuc.TrangChu" %>
<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server">
    <style type="text/css">
        .filter-bar { background: #eef3f8; padding: 10px; border-radius: 4px; margin-bottom: 16px; }
        .news-item { display: flex; gap: 14px; border-bottom: 1px solid #e1e4e8; padding: 14px 0; }
        .news-item img { width: 180px; height: 115px; object-fit: cover; border-radius: 4px; background: #eee; }
        .news-title { font-size: 18px; font-weight: bold; color: #004080; text-decoration: none; }
        .news-meta { font-size: 12px; color: #666; margin: 4px 0 8px 0; }
    </style>
</asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <div class="filter-bar">
        Chuyên mục:
        <asp:DropDownList ID="ddl_ChuyenMuc" runat="server" AutoPostBack="true"
            OnSelectedIndexChanged="ddl_ChuyenMuc_SelectedIndexChanged"></asp:DropDownList>
        &nbsp;&nbsp;Tìm kiếm:
        <asp:TextBox ID="txt_TuKhoa" runat="server" Width="220px"></asp:TextBox>
        <asp:Button ID="btn_TimKiem" runat="server" Text="Tìm" OnClick="btn_TimKiem_Click" />
    </div>

    <asp:Label ID="lb_ThongBao" runat="server" ForeColor="Red"></asp:Label>

    <asp:Repeater ID="rpt_BaiViet" runat="server">
        <ItemTemplate>
            <div class="news-item">
                <img src='<%# Eval("AnhDaiDien") %>' alt='<%# Eval("TieuDe") %>' />
                <div>
                    <a class="news-title" href='ChiTietTin.aspx?id=<%# Eval("MaBaiViet") %>'><%# Eval("TieuDe") %></a>
                    <div class="news-meta">
                        Chuyên mục: <%# Eval("TenChuyenMuc") %> | Tác giả: <%# Eval("TenTacGia") %> |
                        Ngày đăng: <%# Eval("NgayDang", "{0:dd/MM/yyyy HH:mm}") %>
                    </div>
                    <div><%# Eval("TomTat") %></div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
