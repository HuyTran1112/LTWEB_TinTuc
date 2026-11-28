<%@ Page Title="Quản lý chuyên mục" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="QuanLi_ChuyenMuc.aspx.cs" Inherits="QuanLi_ChuyenMuc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphNoiDung" runat="server">
    <div class="box form" style="max-width:100%">
        <h2 class="sec">Quản lý chuyên mục</h2>
        <asp:Label ID="lblThongBao" runat="server" Visible="false"></asp:Label>
        <asp:ValidationSummary ID="vsLoi" runat="server" CssClass="summary" HeaderText="Danh sách các lỗi:" />

        <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnLuu">
            <asp:Label ID="lblCheDo" runat="server" Font-Bold="true" Text="Thêm chuyên mục mới"></asp:Label>
            <div class="row">
                <label>Tên chuyên mục</label>
                <asp:TextBox ID="txtTenCM" runat="server" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTenCM" runat="server" ControlToValidate="txtTenCM" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Tên chuyên mục không được rỗng."></asp:RequiredFieldValidator>
            </div>
            <div class="row">
                <label>Mô tả</label>
                <asp:TextBox ID="txtMoTa" runat="server" MaxLength="300"></asp:TextBox>
            </div>
            <div class="row">
                <label>Thứ tự hiển thị</label>
                <asp:TextBox ID="txtThuTu" runat="server" Text="0" Width="100"></asp:TextBox>
                <asp:CompareValidator ID="cvThuTu" runat="server" ControlToValidate="txtThuTu" Operator="DataTypeCheck" Type="Integer" Display="Dynamic" CssClass="err-inline" Text="*" ErrorMessage="Thứ tự phải là số nguyên."></asp:CompareValidator>
            </div>
            <div class="row">
                <asp:CheckBox ID="chkHienThi" runat="server" Text="Hiển thị trên menu" Checked="true" />
            </div>
            <asp:Button ID="btnLuu" runat="server" Text="Thêm mới" CssClass="btn" OnClick="btnLuu_Click" />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn phu" CausesValidation="false" OnClick="btnHuy_Click" />
        </asp:Panel>
        <br />

        <asp:GridView ID="gvChuyenMuc" runat="server" AutoGenerateColumns="false" DataKeyNames="MaCM" CssClass="grid" GridLines="None"
            EmptyDataText="Chưa có chuyên mục nào." OnRowCommand="gvChuyenMuc_RowCommand">
            <Columns>
                <asp:BoundField DataField="MaCM" HeaderText="Mã" />
                <asp:BoundField DataField="TenCM" HeaderText="Tên chuyên mục" />
                <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
                <asp:BoundField DataField="ThuTu" HeaderText="Thứ tự" />
                <asp:CheckBoxField DataField="HienThi" HeaderText="Hiển thị" ReadOnly="true" />
                <asp:BoundField DataField="SoBai" HeaderText="Số bài đã đăng" />
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSua" runat="server" CommandName="Sua" CommandArgument='<%# Eval("MaCM") %>' CausesValidation="false">Sửa</asp:LinkButton>
                        <asp:LinkButton ID="lnkXoa" runat="server" CommandName="Xoa" CommandArgument='<%# Eval("MaCM") %>' CausesValidation="false"
                            OnClientClick="return confirm('Bạn có chắc muốn xóa chuyên mục này?');">Xóa</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
