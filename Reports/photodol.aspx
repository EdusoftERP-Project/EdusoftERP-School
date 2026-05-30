<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="photodol.aspx.cs" Inherits="Master_photodol"  %>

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
     <style>
  /* Hide native radio */
  .inputRadio {
    display: none;
  }



  /* Hover: invert colors */
  a.toggle-btn:hover {
    background-color: white;
    color: black;
  }

  /* When checked, highlight background white and text black */
  .inputRadio:checked + span {
    background-color: white;
    color: black;
    border-radius: 3px;
    padding: 4px 12px;
  }

  /* Prevent span blocking clicks */
  a.toggle-btn > span {
    pointer-events: none;
  }

  .toggle-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 0px 0px;
  margin: 0 5px;
  font-size: 14px;
  font-weight: 600;
  border: 1px solid #ccc;
  border-radius: 8px;
  background: #f8f9fa;
  color: #333;
  text-decoration: none;
  transition: all 0.25s ease-in-out;
  cursor: pointer;
}

/* Hover effect */
.toggle-btn:hover {
  background: #e9ecef;
  border-color: #999;
  text-decoration: none;
}

/* Active / selected state */
.toggle-btn.active,
.toggle-btn input:checked + span {
  background: #007bff;
  border-color: #007bff;
  color: #fff;
  box-shadow: 0 2px 6px rgba(0, 123, 255, 0.4);
}

/* Hide the actual radio */
.toggle-btn input {
  display: none;
}

</style>
    <div class="container mt-4">


<div class="header" style="display: flex; justify-content: center; align-items: center; background: #3b3c3c14 !important; width: 100%; box-sizing: border-box; padding: 0;">
 

  <!-- Right corner -->
  <div class="btn-group btn-group-toggle" data-toggle="buttons">
    <a href="../Reports/Detaisforidcard.aspx" class="toggle-btn" style="padding:5px;"
       onclick="window.open('../Reports/Detaisforidcard.aspx', '_self'); return false;">
      <input type="radio" name="Chknewupdate" value="2" id="rbtIdDetail" class="inputRadio"  />
      <span>&nbsp;&nbsp;&nbsp;ID DETAIL&nbsp;&nbsp;&nbsp;</span>
    </a>
    <a href="../Reports/photodol.aspx" class="toggle-btn" 
       onclick="window.open('../Reports/photodol.aspx', '_self'); return false;">
      <input type="radio" name="Chknewupdate" value="1" id="rbtZip" class="inputRadio" checked />
      <span>&nbsp;&nbsp;&nbsp;ZIP&nbsp;&nbsp;&nbsp;</span>
    </a>
  </div>
</div>

        <br />

    <div class="row">
         <div class="col-md-12">    <asp:UpdatePanel ID="updFilters" runat="server" UpdateMode="Conditional">   
                   <ContentTemplate>           
        <div class="col-md-3">
            <label for="ddlBatch">Section</label>
            <asp:DropDownList ID="ddlBatch" runat="server" CssClass="form-control"
                AutoPostBack="true"  OnSelectedIndexChanged="ddlBatch_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        
        <div class="col-md-3">
            <label for="ddlClass">Standard</label>
          <%--  <asp:DropDownList ID="ddlClass" runat="server" CssClass="form-control">
                <asp:ListItem Text="YYY" Value="" />
            </asp:DropDownList>--%>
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
    <div class="col-md-12 text-center"style="top:6px">
        <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary mr-2" 
            Text="Search" OnClick="btnSearch_Click" />

        <asp:Button ID="btnDownload" runat="server" Text="Download Selected"
            CssClass="btn btn-success" OnClick="btnDownload_Click" />
    </div>
</div>

</div>

    <br />
    <br />



        <div class="table-responsive" >
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover">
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
                    <asp:TemplateField HeaderText="Photo">
                        <ItemTemplate>
                            <asp:Image ID="imgPhoto" runat="server" Width="100px" CssClass="img-thumbnail" ImageUrl='<%# Eval("FilePath") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>              
    <EmptyDataTemplate>
        <tr>
            <td colspan="5" class="text-center text-danger">
                No Record Found
            </td>
        </tr>
    </EmptyDataTemplate>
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
