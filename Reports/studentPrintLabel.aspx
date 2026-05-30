<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="studentPrintLabel.aspx.cs" Inherits="Reports_studentPrintLabel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <style>
        .thead-dark th {
            font-size: 18px !important;
            background-color: lightseagreen;
            text-align: center;
        }

        .table td, .table th {
            text-align: center;
            padding: 10px;
            border: 1px solid #dee2e6;
        }

        .table tbody tr:hover {
            background-color: #f1f1f1;

        }

        label {
    font-weight: bold;
    margin-bottom: 5px;
    display: block;
    font-size:15px;
}

        .btn-group-center {
            display: flex;
            justify-content: center;
            gap: 15px;
            margin-top: 25px;
        }

        .img-thumbnail {
            max-height: 100px;
        }

    </style>
    <div class="container mt-4"> 
        
        <div class="row">
         <div class="col-md-12"> 
             <asp:UpdatePanel ID="updFilters" runat="server" UpdateMode="Conditional">   
                   <ContentTemplate>
        <div class="col-md-3">
            <label for="ddlBatch">Section</label>
            <asp:DropDownList ID="ddlBatch" runat="server" CssClass="form-control"
                AutoPostBack="true"  OnSelectedIndexChanged="ddlBatch_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        
        <div class="col-md-3">
            <label for="ddlClass">Standard</label>      
             <asp:DropDownList ID="ddlClass" runat="server" CssClass="form-control"
                AutoPostBack="true"  OnSelectedIndexChanged="ddlStand_SelectedIndexChanged">
                 <asp:ListItem Text="YYY" Value="" />
            </asp:DropDownList>
        </div>

        <div class="col-md-3">
            <label for="ddlClass">Division</label>
            <asp:DropDownList ID="ddlDivision" runat="server" CssClass="form-control">
                <asp:ListItem Text="YYY" Value="" />
            </asp:DropDownList>
        </div>
 </ContentTemplate>
</asp:UpdatePanel>
        <div class="col-md-3">
            <label for="txtStudentCode">Student Code</label>
            <asp:TextBox ID="txtStudentCode" runat="server" CssClass="form-control"
                placeholder="YYY" ></asp:TextBox>
        </div><div class="col-md-1"> </div>
    </div> </div>
        <br />
    
    <div class="row justify-content-center !important">
    <div class="col-md-12 text-center">
        <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary mr-2" 
            Text="Search" OnClick="btnSearch_Click" />

       <asp:Button ID="btnExportPDF" runat="server" Text="Export to PDF" CssClass="btn btn-success" OnClick="btnExportPDF_Click" />



    </div>
        <div id="divLabels" runat="server"></div>
</div>

</div>

    <br />
    <br />



        <div class="table-responsive" >
            <%--<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover">--%>
              <asp:GridView ID="GridView1" runat="server" DataKeyNames="Applicant_type,Batch_Code,Class_Name" 
    AutoGenerateColumns="False" CssClass="table table-bordered table-hover">                
                <HeaderStyle CssClass="thead-dark"/>

                <Columns>
                    <asp:TemplateField HeaderText="Select">
                        <HeaderTemplate>
                            <div class="text-center">
                                <asp:CheckBox ID="chkHeader" runat="server" CssClass="form-check-input" onclick="toggleSelectAll(this);" />
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="text-center">
                                <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check-input" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Applicant_Type" HeaderText="Student Code" />
                    <asp:BoundField DataField="Batch_Code" HeaderText="Section" />
                    <asp:BoundField DataField="Class_Name" HeaderText="Standard" />
                   
                </Columns>
            </asp:GridView>
        </div>
    

    <script type="text/javascript">
        function toggleSelectAll(headerCheckbox) {
            var grid = document.getElementById('<%= GridView1.ClientID %>');
            var checkboxes = grid.getElementsByTagName("input");
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].type === "checkbox" && checkboxes[i] !== headerCheckbox) {
                    checkboxes[i].checked = headerCheckbox.checked;
                }
            }
        }

        window.addEventListener("beforeunload", function (event) {
            // Prevent the prompt message when reloading
            if (document.getElementById("GridView1") && document.getElementById("GridView1").value === "") {
                event.returnValue = '';  // Necessary for Chrome
            }
        });

        // Trigger the refresh without warning
        function refreshPage() {
            window.location.reload();
        }

        function customReload() {
            // Indicate that page is being refreshed and data is saved
            document.getElementById("formId").submit(); // Optional: submit form here
            window.location.href = window.location.href;  // Refresh page without prompt
        }





    </script>
</asp:Content>
