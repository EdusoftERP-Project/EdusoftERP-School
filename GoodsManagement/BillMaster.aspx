<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="BillMaster.aspx.cs" Inherits="Master_BillMaster"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    </style>

    <div class="main-content">
        <div class="container"style="width: 90%;">
            <div class="row">
                <div class="col-md-12">
                    <%--<br />--%>
                    <div class="panel panel-default">
                        <div class="panel-heading text-right" style="background-color: aliceblue;">   
                            <i class="fa fa-external-link-square"></i><B style="margin-right: 1100px;"">Bill Master</B>
                           <b> <asp:Button ID="Button6" runat="server" Text="+ ADD BILL" Class="btn btn-primary" PostBackUrl="BillMasterentry.aspx" style="background-color: blueviolet;"/></b>
                        </div>
                        <div class="container-fluid">                           
                            <div class="row">
                                <div class="col-12">
                                <div style="width: auto;">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="id" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px; Width:50px;"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Shop Name ">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("shopname") %>' style="text-align:left; Width:500px;text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Bill No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("BillNO") %>' Width="20" style="text-align:left;text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Start Date ">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("startdate") %>' Width="40"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                     
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="updt" runat="server" CssClass="btn" ToolTip="Edit" Font-Bold="true" OnCommand="updt_Command" CommandArgument='<%# Eval("id").ToString() %>' ImageUrl="~/img/gedt.png" Width="40px" Height="32px" />
                                                     <asp:ImageButton ID="lnkdelete" runat="server" CssClass="btn"  ToolTip="Delete"  Font-Bold="true"  OnCommand="lnkdelete_Command1" CommandArgument='<%# Eval("id").ToString() %>' ImageUrl="~/img/gcls.png" Width="40px" Height="32px" />
                                                </ItemTemplate>
                                            </asp:TemplateField>                                           
                                        </Columns>
                                        <EditRowStyle BackColor="#214072" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
                                        <%--<SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />--%>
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
    <script type="text/javascript">

      function ConfirmationBox(id) {
          var result = confirm('Are You Sure To Delete( Shop Name:' + id + ') Details');
          if (result) {
              return true;
          }
          else {
              return false;
          }
        }        
    </script>
</asp:Content>
