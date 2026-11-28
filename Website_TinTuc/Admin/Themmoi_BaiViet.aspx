<%@ Page Title="Viết bài mới" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="Themmoi_BaiViet.aspx.cs" Inherits="Themmoi_BaiViet" %>
<%@ Register Assembly="FreeTextBox" Namespace="FreeTextBoxControls" TagPrefix="FTB" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box form" style="max-width:100%">
        <h2 class="sec">Viết bài mới</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="summary" HeaderText="Danh sách các lỗi:" />

        <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnLuu">
            <div class="row">
                <label>Tiêu đề</label>
                <asp:TextBox ID="txtTieuDe" runat="server" MaxLength="250"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTieuDe" runat="server" ControlToValidate="txtTieuDe" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tiêu đề không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <div class="row">
                <label>Chuyên mục</label>
                <asp:DropDownList ID="ddlChuyenMuc" runat="server"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvChuyenMuc" runat="server" ControlToValidate="ddlChuyenMuc" InitialValue="" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Vui lòng chọn chuyên mục."></asp:RequiredFieldValidator>
            </div>
            <div class="row">
                <label>Tóm tắt (tối đa 500 ký tự)</label>
                <asp:TextBox ID="txtTomTat" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTomTat" runat="server" ControlToValidate="txtTomTat" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tóm tắt không được rỗng."></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revTomTat" runat="server" ControlToValidate="txtTomTat" Display="Dynamic" CssClass="err-inline" Text="*" ValidationExpression="^[\s\S]{0,500}$" ErrorMessage="Tóm tắt tối đa 500 ký tự."></asp:RegularExpressionValidator>
            </div>
            <div class="row">
                <label>Ảnh đại diện (jpg, png, gif, webp - tối đa 2MB)</label>
                <asp:FileUpload ID="fuAnh" runat="server" />
                <asp:CustomValidator ID="cvAnh" runat="server" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Ảnh đại diện không hợp lệ (sai định dạng hoặc lớn hơn 2MB)." OnServerValidate="cvAnh_ServerValidate"></asp:CustomValidator>
            </div>
            <div class="row">
                <label>Nội dung</label>
                <FTB:FreeTextBox ID="ftbNoiDung" runat="server" Width="100%" Height="400px"
                    ImageGalleryPath="~/AnhCC/" ImageGalleryUrl="ftb.imagegallery.aspx?rif={0}&cif={0}" />
                <asp:CustomValidator ID="cvNoiDung" runat="server" Display="None" ErrorMessage="Nội dung bài viết không được rỗng." OnServerValidate="cvNoiDung_ServerValidate"></asp:CustomValidator>
            </div>
            <asp:Panel ID="pnlNoiBat" runat="server" CssClass="row">
                <asp:CheckBox ID="chkNoiBat" runat="server" Text="Đánh dấu là tin nổi bật" />
            </asp:Panel>
            <asp:Button ID="btnLuu" runat="server" Text="Lưu bài viết" CssClass="btn" OnClick="btnLuu_Click" />
            <asp:HyperLink ID="hlQuayLai" runat="server" NavigateUrl="~/Admin/Quanli_BaiViet.aspx" CssClass="btn phu" Text="Quay lại"></asp:HyperLink>
        </asp:Panel>
    </div>
</asp:Content>
