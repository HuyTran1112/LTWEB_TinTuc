<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="BTL_WebTinTuc.TrangChu" %>
<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server">
    
    <style type="text/css">
        .section-title {
            font-size: 18px;
            font-weight: 700;
            color: #111827;
            margin: 0 0 14px 0;
            padding-left: 10px;
            border-left: 4px solid #c62828;
            line-height: 1.2;
        }
        .news-card {
            display: flex;
            gap: 16px;
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            padding: 12px;
            margin-bottom: 14px;
            transition: box-shadow 0.15s;
        }
        .news-card:hover {
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        }
        .news-thumb-wrap {
            flex: 0 0 210px;
            height: 130px;
            background: #e5e7eb;
            border-radius: 4px;
            overflow: hidden;
        }
        .news-thumb {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: block;
        }
        .news-body {
            flex: 1;
            min-width: 0;
        }
        .news-cat {
            font-size: 12px;
            font-weight: 700;
            color: #c62828;
            text-transform: uppercase;
            margin-bottom: 4px;
            display: inline-block;
        }
        .news-title {
            display: block;
            font-size: 18px;
            font-weight: 700;
            color: #111827;
            margin-bottom: 6px;
            line-height: 1.35;
        }
        .news-title:hover { color: #c62828; }
        .news-summary {
            font-size: 14px;
            color: #4b5563;
            margin: 0 0 8px 0;
            line-height: 1.45;
        }
        .news-meta {
            font-size: 12px;
            color: #6b7280;
        }
        .empty-msg {
            display: block;
            color: #6b7280;
            font-size: 15px;
            padding: 20px;
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
        }
        @media (max-width: 720px) {
            .news-card { flex-direction: column; }
            .news-thumb-wrap { flex: none; width: 100%; height: 180px; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <h2 class="section-title">
        <asp:Label ID="lb_TieuDeDanhSach" runat="server" Text="Tin mới nhất" />
    </h2>

    <asp:Repeater ID="rpt_BaiViet" runat="server">
        <ItemTemplate>
            <div class="news-card">
                <a class="news-thumb-wrap" href='<%# "ChiTietTin.aspx?id=" + Eval("MaBaiViet") %>'>
                    <img class="news-thumb" src='<%# LayDuongDanAnh(Eval("AnhDaiDien")) %>'
                        onerror="this.style.visibility='hidden'" alt='<%# Eval("TieuDe") %>' />
                </a>
                <div class="news-body">
                    <a class="news-cat" href='<%# "TrangChu.aspx?cm=" + Eval("MaChuyenMuc") %>'>
                        <%# Eval("TenChuyenMuc") %>
                    </a>
                    <a class="news-title" href='<%# "ChiTietTin.aspx?id=" + Eval("MaBaiViet") %>'>
                        <%# Eval("TieuDe") %>
                    </a>
                    <p class="news-summary"><%# Eval("TomTat") %></p>
                    <div class="news-meta">
                    <%# Eval("TenTacGia") %> &middot; <%# Eval("NgayDang", "{0:dd/MM/yyyy HH:mm}") %>                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lb_ThongBao" runat="server" CssClass="empty-msg" Visible="false" />
</asp:Content>
