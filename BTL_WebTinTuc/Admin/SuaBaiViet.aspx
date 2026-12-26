<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="SuaBaiViet.aspx.cs" Inherits="BTL_WebTinTuc.Admin.SuaBaiViet" %>
<%@ Register assembly="FreeTextBox" namespace="FreeTextBoxControls" tagprefix="FTB" %>

<asp:Content ID="ct_Head" ContentPlaceHolderID="cph_Head" runat="server"></asp:Content>

<asp:Content ID="ct_NoiDung" ContentPlaceHolderID="cph_NoiDung" runat="server">
    <a href="QuanLyBaiViet.aspx">&laquo; Quay lại danh sách bài viết</a>
    <h2>SỬA BÀI VIẾT</h2>

    Tiêu đề:<br />
    <asp:TextBox ID="txt_TieuDe" runat="server" Width="520px"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfv_TieuDe" runat="server" ControlToValidate="txt_TieuDe"
        ErrorMessage="Vui lòng nhập tiêu đề" ForeColor="Red" Display="Dynamic" />
    <br /><br />

    Tóm tắt:<br />
    <asp:TextBox ID="txt_TomTat" runat="server" TextMode="MultiLine" Rows="3" Width="520px"></asp:TextBox>
    <br /><br />

    Chuyên mục:<br />
    <asp:DropDownList ID="ddl_ChuyenMuc" runat="server" Width="260px"></asp:DropDownList>
    <br /><br />

    Ảnh cũ:<br />
    <asp:Image ID="img_AnhCu" runat="server" Width="180px" /><br /><br />

    Ảnh mới (bỏ trống nếu giữ ảnh cũ):<br />
    <asp:FileUpload ID="ful_AnhDaiDien" runat="server" Width="360px" />
    <br /><br />

    Nội dung:<br />
    <FTB:FreeTextBox ID="ftb_NoiDung" runat="server" ImageGalleryPath="~/AnhNoiDung/" Width="760px" Height="280px"
        ToolbarLayout="ParagraphMenu,FontFacesMenu,FontSizesMenu,FontForeColorsMenu|Bold,Italic,Underline,Strikethrough;Superscript,Subscript,RemoveFormat|JustifyLeft,JustifyRight,JustifyCenter,JustifyFull;BulletedList,NumberedList,Indent,Outdent;CreateLink,Unlink,InsertImage,InsertRule|Cut,Copy,Paste;Undo,Redo,Print,InsertImageFromGallery">
    </FTB:FreeTextBox>
    <br /><br />

    <asp:Button ID="btn_CapNhat" runat="server" Text="Cập nhật" OnClick="btn_CapNhat_Click" />
</asp:Content>

