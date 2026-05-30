
<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="uploadpdf.aspx.cs" Inherits="Master_uploadpdf"  %>


   
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<style>
    body {
        background: #f4f7fa;
        font-family: 'Segoe UI', sans-serif;
    }
    .card {
        border-radius: 12px;
        box-shadow: 0 3px 10px rgba(0,0,0,0.1);
    }
    .btn-custom {
        background-color: #007bff;
        color: white;
        border: none;
        padding: 8px 18px;
        border-radius: 6px;
        transition: 0.3s;
    }
    .btn-custom:hover {
        background-color: #0056b3;
    }
    .gridview-header {
        background-color: #009688 !important;
        color: white !important;
        text-align: center;
        font-size: 15px;
    }
    .gridview-row {
        background-color: #ffffff;
        text-align: center;
    }
    .gridview-row:hover {
        background-color: #f1f1f1;
    }
</style>

<div class="container py-5">
    <div class="card p-4">
        <h3 class="text-center mb-4 text-primary">📄 Monthly Newsletter Upload</h3>
			<div class="row mb-3" style="margin-right: 0px;margin-left: 187px;">
            <div class="col-md-4 offset-md-2">
                <label class="form-label">Select Month</label>
                <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Month --" Value="" />
                    <asp:ListItem Text="January" Value="01" />
                    <asp:ListItem Text="February" Value="02" />
                    <asp:ListItem Text="March" Value="03" />
                    <asp:ListItem Text="April" Value="04" />
                    <asp:ListItem Text="May" Value="05" />
                    <asp:ListItem Text="June" Value="06" />
                    <asp:ListItem Text="July" Value="07" />
                    <asp:ListItem Text="August" Value="08" />
                    <asp:ListItem Text="September" Value="09" />
                    <asp:ListItem Text="October" Value="10" />
                    <asp:ListItem Text="November" Value="11" />
                    <asp:ListItem Text="December" Value="12" />
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label class="form-label">Select PDF File</label>
                <asp:FileUpload ID="FileUpload1" runat="server" accept=".pdf" CssClass="form-control" />
            </div>
				  
        </div>
      <div class="text-center">
            <asp:Button ID="btnUpload" runat="server" Text="Upload PDF" CssClass="btn btn-custom" OnClick="btnUpload_Click" />
        </div>

        <div class="text-center mt-3">
            <asp:Label ID="lblMessage" runat="server" Font-Size="Medium" />
        </div>
    </div>

    <div class="card mt-5 p-3">
        <h5 class="text-center text-secondary mb-3" style="color:#0dcaf0 !important;">Uploaded Newsletters</h5>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
            CssClass="table table-bordered table-hover"
            HeaderStyle-CssClass="gridview-header"
            RowStyle-CssClass="gridview-row"
            DataKeyNames="Id"
            OnRowEditing="GridView1_RowEditing"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            OnRowDeleting="GridView1_RowDeleting">

            <Columns>
                 <asp:BoundField DataField="UploadDate" HeaderText="Uploaded On" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="true"/>
                <asp:BoundField DataField="FileName" HeaderText="File Name" ReadOnly="true"/>
                <asp:BoundField DataField="MonthName" HeaderText="Month" ReadOnly="true"/>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="Edit" CssClass="btn btn-sm btn-primary me-2" />
                        <asp:HyperLink ID="lnkDownload" runat="server" 
                            Text="Download" CssClass="btn btn-sm btn-success"
                            Target="_blank" NavigateUrl='<%# Eval("FilePath") %>' />
                        <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="Delete" CssClass="btn btn-sm btn-danger me-1" OnClientClick="return confirm('Delete?');" />

                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

<HeaderStyle CssClass="gridview-header"></HeaderStyle>

<RowStyle CssClass="gridview-row"></RowStyle>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlUpdate" runat="server" Visible="false" CssClass="card p-3 mt-4">
        <h5 class="text-center text-info">Update Selected Newsletter</h5>
        <asp:HiddenField ID="HiddenId" runat="server" />
        <div class="text-center">
            <asp:FileUpload ID="FileUploadUpdate" runat="server" accept=".pdf" CssClass="form-control w-50 d-inline-block" />
            <asp:Button ID="btnUpdatePdf" runat="server" Text="Update PDF" OnClick="btnUpdatePdf_Click" CssClass="btn btn-success ms-2" />
        </div>
    </asp:Panel>
</div>

</asp:Content>