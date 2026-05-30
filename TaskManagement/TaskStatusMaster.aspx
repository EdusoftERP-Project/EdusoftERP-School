<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TaskStatusMaster.aspx.cs" Inherits="TaskManagement_TaskStatusMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        td {
            font-size: 14px;
            text-align: center;
            justify-content: flex-start;
        }

       /* th {
            text-align: left;
            font-size: 12px;
        }*/
        .HR {
            text-align: center !important;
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

        .labelst {
            font-size: 12px;
            font-weight: bold;
        }
             
        .status-item {
            text-align: left !important;            
        }



    </style>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Task >> Task Status Master </span>
    <div class="main-content">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading text-right">
                            <%-- <asp:TextBox ID="txtSearch" runat="server" Placeholder="Search" CssClass="form-control" style="width:max-content;display:inline-block;" OnPageIndexChanging="OnPaging"  
    AutoPostBack="True"> </asp:TextBox>--%>
                            <b>
                                <asp:Button ID="Button6" runat="server" Text=" + ADD STATUS" Class="btn btn-primary" PostBackUrl="TaskStatusEntry.aspx" /></b>
                        </div>
                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-12">
                                    <div style="width: 100%; height: 100%; padding: 9px">
                                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True" OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>

                                                <asp:TemplateField HeaderText="SR NO" >
                                                      <HeaderStyle HorizontalAlign="Center" CssClass="HR" />
                                                    <ItemStyle Width="100px" CssClass="sr-item" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="STATUS NAME">
                                                    <ItemStyle CssClass="status-item" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label10" runat="server" Text='<%#Eval("NAME") %>' CssClass="status-label" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Action">
                                                    <HeaderStyle Width="90px"  CssClass="HR"/>
                                                    <ItemStyle Width="90px" CssClass="action-item" />
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="updt" runat="server" CssClass="btn" ToolTip="Edit" OnCommand="updt_Command"
                                                            CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gedt.png" Width="35px" Height="28px" />
                                                        <asp:ImageButton ID="lnkdelete" runat="server" CssClass="btn" ToolTip="Delete" OnCommand="lnkdelete_Command1"
                                                            CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gcls.png" Width="35px" Height="28px" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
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
    <script type="text/javascript">

<%--        $("#<%=txtSearch.ClientID%>").keypress(function () {
            console.log("Handler for .keypress() called.");
            __doPostBack(this.name, 'OnKeyPress');
        });--%>

        function ConfirmationBox(id) {
            var result = confirm('Are You Sure To Delete (' + id + ') Details');
            if (result) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
</asp:Content>
