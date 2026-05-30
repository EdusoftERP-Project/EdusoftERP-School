<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="ComputerPartsReports.aspx.cs" Inherits="GoodsManagement_ComputerPartsReports"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <style>
    
   
.gridview-bordered {
    border-collapse: collapse;
    width: 95%;
    border: 1px solid black;
    mask-border-outset: inherit;
}

/* Header cell styles */
.gridview-bordered th {
    padding: 8px;
    background-color: skyblue;
    color: black;
    text-align: center;
    border: 1px solid black;
}

.gridview-bordered td {
    padding: 8px;
    border: 1px solid black;
}


.gridview-bordered tr:nth-child(even) {
    background-color: #f5f4f9;
    text-align: center;
   border-image-outset: 15px;
    border-style:hidden;

    
}

.gridview-bordered tr:nth-child(odd) {
    background-color: #ffffff;
    text-align: center;
    border-style:hidden;
    border-image-outset: 15px;
    
}

.gridview-bordered tfoot td {
    background-color: black;
    color: black;
    border: 1px solid black;
}
.gridview-bordered tr.selected {
    background-color: skyblue;
    font-weight: bold;
    border: 1px solid black;
}



  </style>

    <div class="main-content">
         <div class="col-md-3">
                       </div>
        <div class="container">
           
            <div class="row">
                 
                <div class="col-md-6;" style=" width: 92%; margin-left: 10px;">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading" style="background-color: lightgray;">
                           <%-- <i class="fa fa-external-link-square"></i><b style="font-size: 15px;">COMPUTER PARTS REPORTS</b>--%>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='ComputerPartsReports.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row" style="padding: 10px;">    
                                 <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Bill Number </label>
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="Textserial" ErrorMessage="*" ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="True" />
<asp:TextBox ID="Textserial" runat="server" CssClass="form-control" autocomplete="off" Placeholder="Enter Bill Date" style="margin-left: 6px; width: 500px"></asp:TextBox>
                                            </div>
                                        </div>      
                                               <div class="col-md-6">
                                                  <div class="form-group">
                                                <label class="control-label">Company /Shop Name.</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="textshopname" ErrorMessage="*" ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="textshopname" runat="server" CssClass="form-control" AutoPostBack="true"  Placeholder="Enter Rate"></asp:TextBox>
                                                    </div>
                                                 </div>
                                                   <div class="col-md-6">
                                                    <div class="form-group">
                                                           <label class="control-label">Bill Date </label>
<asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="Group1" ControlToValidate="textBillDate" ErrorMessage="*" ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="True" />
<asp:TextBox ID="textBillDate" runat="server" CssClass="form-control" autocomplete="off" Placeholder="Enter Bill Date" style="margin-left: 6px; width: 500px"></asp:TextBox>

                                                    </div>
                                                    </div>                            
                                <div class="col-md-6 text-center">
                                  <asp:Button ID="Button4" class="btn btn-warning pull-right" runat="server" Text="Print" OnClick="printPage" style="background-color: dodgerblue; font-size: 17px; margin: 20px; position: relative; width:30%; right: 100px;" />
                                 <asp:Button ID="submit" class="btn btn-warning   pull-right" runat="server" Text="Submit" OnClick="Btn_GetData" style="background-color: dodgerblue; font-size: 17px; margin: 20px; width:30%; position: relative; right: 100px; "/>

                               </div>
                        </div>

                    </div>
                </div>
                
            </div>
                                </div>
                                    <div class="container-fluid">                           
                            <div class="row">
                                <div class="col-12">
                                <div style="width: 95%; height: 100%;  margin-left: 0px; ">
                                     <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="ID"
    CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None"
    Font-Size="12px" AllowPaging="True" OnPageIndexChanging="OnPageIndexChanging1"
    ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center"
    OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found"
    PageSize="20" Width="99%" ShowFooter="true" CssClass="gridview-bordered">

    <AlternatingRowStyle BackColor="White" />
    <Columns>
        <asp:TemplateField HeaderText="SR NO">
            <ItemTemplate>
                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
            </ItemTemplate>
            <FooterTemplate>
                <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="15px" style="margin-left:5px; text-transform: uppercase;"></asp:Label>
            </FooterTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Description of Goods ">
            <ItemTemplate>
                <asp:Label ID="lblpartname" runat="server" Text='<%#Eval("Parts_Name") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
            </ItemTemplate>
           <FooterTemplate>
                <asp:Label ID="lblTotalDescription" runat="server" Text="Total" Font-Size="15px" style="margin-left:5px; text-transform: uppercase;"></asp:Label>
            </FooterTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Quantity ">
            <ItemTemplate>
                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("Quantity") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
                <asp:Label ID="lblFooterTotalQuantity" runat="server" Text="0" Font-Size="15px" style="margin-left:5px; text-transform: uppercase;"></asp:Label>
            </FooterTemplate>
        </asp:TemplateField>
        <asp:TemplateField>
            <HeaderTemplate>
                RATE<br /><i style="color:red; text-align: center;"> (After Disc, if Any)</i>
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Label ID="lblRate" runat="server" Text='<%#Eval("Rate") %>' Width="130" style="text-transform: uppercase;"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="TOTAL AMOUNT">
            <ItemTemplate>
                <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("Total_Amount") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
                <asp:Label ID="lblFooterTotalAmount" runat="server" Text="0.00" Font-Size="15px" style="margin-left:5px; text-transform: uppercase;"></asp:Label>
            </FooterTemplate>
        </asp:TemplateField>
    </Columns>

    <EditRowStyle BackColor="#214072" />
    <FooterStyle BackColor="skyblue" Font-Bold="True" ForeColor="black" />
    <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
    <PagerStyle CssClass="cssPager" />
    <RowStyle BackColor="#f5f4f9" Height="32px" />
    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
</asp:GridView>


                                </div>
                            </div>
                            </div>
                        </div>  
                                
                            
        </div>
         <div class="col-md-3">
                       </div>
    </div>


    <script language="javascript" type="text/javascript">

  </script>

</asp:Content>
