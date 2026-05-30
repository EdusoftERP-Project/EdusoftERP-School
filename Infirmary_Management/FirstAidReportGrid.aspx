<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="FirstAidReportGrid.aspx.cs" Inherits="FirstAidReportGrid"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   
    <head>
        <style>
         td {
            font-size: 14px;
            text-align:center;
            justify-content:flex-start;
        }
        th{
            text-align:center;
            font-size: 12px;
        }
        .cssPager td {
            padding-left: 4px;
            padding-right: 4px;
            text-align: -webkit-left;
            font-size: 15px;
            background-color: #a5811c6e;
            color: #fff;
        }
        .modal4 {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 9999;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }

        #divImage {
            display: none;
            z-index: 99999;
            position: fixed;
            top: 50px;
            left: 0;
            background-color: White;
            height: 260px;
            width: 500px;
            padding: 3px;
            border: solid 1px black;
        }
        .labelst
        {
            font-size:12px;
            font-weight:bold;
        }

       
    .filter-section {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        margin: 0 auto;
        width: 50%; /* Adjust width as needed */
        max-width: 600px; /* Optional: restrict maximum width */
    }

    .centered-form label,
    .centered-form input {
        margin: 10px 0; /* Space between elements */
    }
    <style> 

        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
        .style1
        {
            width: 177px;
        }


  .fontgrd{
  font-size: 15px;
  background: -webkit-linear-gradient(red,#D91656 , #6256CA);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
}



html, body {
  height: 100%;
  margin: 0;
}

main {
  height: inherit;
  display: flex;
  justify-content: center;
  align-items: center;
}

/* Label and input styling */
label {
  display: block;
  font-size: 24px;
  font-weight: 700;
  margin-bottom: 8px;
}

input[type=text] {
  display: block;
  width: 500px;
  height: 30px;
  padding: 0 8px;
  border: 3px solid light-gray;
}

input[type=text]:focus {
  outline: none;
  border: 3px solid transparent;
  background-image: linear-gradient(white, white), linear-gradient(315deg, rgb(236, 160, 255), rgb(170, 178, 255), rgb(132, 255, 201));
  background-origin: border-box;
  background-clip: padding-box, border-box;
  animation: bg-hue 2s linear infinite;
}
.ddlclass{
    outline: none;
  border: 3px solid transparent;
  background-image: linear-gradient(white, white), linear-gradient(315deg, rgb(236, 160, 255), rgb(170, 178, 255), rgb(132, 255, 201));
  background-origin: border-box;
  background-clip: padding-box, border-box;
  animation: bg-hue 2s linear infinite;
}
.ddlclass {
    display: block;
    width: 500px;
    height: 30px;
    padding: 0 8px;
    border: 3px solid light-gray;
}
.main-content {
    outline: none;
    background-image: linear-gradient(white, white), linear-gradient(315deg, rgb(236, 160, 255), rgb(170, 178, 255), rgb(132, 255, 201));
    background-origin: border-box;
    background-clip: padding-box, border-box;
    animation: bg-hue 110s linear infinite;
    display: block;
    padding: 0 8px;
}
/* @keyframes for the gradient animation */
@keyframes bg-hue {
  100% {
    filter: hue-rotate(360deg);
  }
}


    

</style>
 
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script> 
    <script>
        $(document).ready(function () {

            $('#<%= txtStartDate.ClientID %>').mask("99/99/9999", { placeholder: "dd/mm/yyyy" });
            $('#<%= txtEndDate.ClientID %>').mask("99/99/9999", { placeholder: "dd/mm/yyyy" });

            $("#<%= txtStartDate.ClientID %>").datepicker({
                dateFormat: 'dd/mm/yy' 
            });
                $("#<%= txtEndDate.ClientID %>").datepicker({
                    dateFormat: 'dd/mm/yy'
                });
        });

        function ConfirmationBox(id) {
            var result = confirm('Are You Sure To Delete (' + id + ') Details');
            return result;
        }
    </script>
</head>





    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Infirmary >> Infirmary List</span>

    <div class="filter-section" style="width:50%; ">
       <table id="table1" class=" table-condensed table-bordered" style="width: 100%; margin: 0px auto" align="center">

            <tr>
                <td><b>
 <asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="labelst" ></asp:Label>
                    </b></td>
                <td>
<asp:TextBox style="width: 130px;" ID="txtStartDate" runat="server" CssClass="form-control" AutoComplete="off" Placeholder="dd/mm/yyyy" />
           
                    </td>
                <td>&nbsp; 
                    
<asp:Label ID="lblEndDate" runat="server" Text="End Date:" CssClass="labelst"></asp:Label>
                </td>
                <td>
                    <asp:TextBox style="width: 130px;" ID="txtEndDate" runat="server" CssClass="form-control" AutoComplete="off"  Placeholder="dd/mm/yyyy"/> 
                </td>
            </tr>
        </table>
        <br />


<asp:Button ID="btnFilter" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnFilter_Click" style="width: 30%; align-items: center; margin: 10px; padding: 10px; border: none; border-radius: 5px; background: linear-gradient(135deg, #6a11cb, #2575fc); color: white; font-size: 22px; cursor: pointer;" 
    onmouseover="this.style.background='linear-gradient(135deg, #2575fc, #6a11cb)'; this.style.transform='scale(1.05)';" 
    onmouseout="this.style.background='linear-gradient(135deg, #6a11cb, #2575fc)'; this.style.transform='scale(1)';" /> <br />
<%--<asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary"  />--%>


</div>
    <div class="main-content">
        <div class="container"style="width:auto;">
            <div class="row">
                <div class="col-md-12">
                    <%--<br />--%>
                    <div class="panel panel-default">
                        <%--<div class="panel-heading text-right">                             
                           <b> <%--<asp:Button ID="Button6" runat="server" Text="+ ADD FirstAId" Class="btn btn-primary" PostBackUrl="FirstAid.aspx" />--%></b>
                        
                        <div class="container-fluid">                           
                            <div class="row">
                                <div class="col-12">
                                <div style="width: auto;">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="Tid" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                          
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="0px" style="margin-left:5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="First Aid Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("firstaiddate") %>' style="text-align:center" Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Student Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Name") %>' Width="20"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Class">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("Class_Name") %>' Width="40"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                             
                                            <asp:TemplateField HeaderText="Admission No">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%#Eval("Form_Number") %>' Width="80"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Occured Place">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%#Eval("occurredplace") %>' Width="100"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                               <asp:TemplateField HeaderText="Injured Area">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("injuredarea_id") %>' style="text-align:center" Width="135"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Informed Parent By">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("informedparentby") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="updt" runat="server" CssClass="btn" ToolTip="Edit" Font-Bold="true" OnCommand="updt_Command" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gedt.png" Width="40px" Height="32px" />
                                                     <asp:ImageButton ID="lnkdelete" runat="server" CssClass="btn"  ToolTip="Delete"  Font-Bold="true"  OnCommand="lnkdelete_Command1" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gcls.png" Width="40px" Height="32px" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                                                                    
                                        </Columns>
                                        <EditRowStyle BackColor="#214072" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>    
    

</asp:Content>
