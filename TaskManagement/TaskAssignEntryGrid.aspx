<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="TaskAssignEntryGrid.aspx.cs" Inherits="TaskManagement_TaskAssignEntryGrid"  %>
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
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Task >> Task Assign </span>
    <div class="main-content">
        <div class="container"style="width:auto;">
            <div class="row">
                <div class="col-md-12">
                    <%--<br />--%>
                    <div class="panel panel-default">
                        <div class="panel-heading text-right">                             
                           <b> <asp:Button ID="Button6" runat="server" Text="+ ADD TASK" Class="btn btn-primary" PostBackUrl="TaskAssignEntryPage.aspx" /></b>
                        </div>
                        <div class="container-fluid">                           
                            <div class="row">
                                <div class="col-12">
                                <div style="width: 100%; height: 100%; padding:9px">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%#Eval("Date") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                              <asp:TemplateField HeaderText="TIME">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%#Eval("Start_Time") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="TASK">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Task_Name") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="ACTION">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Urgency") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="DUE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("Due_Date") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="DUE TIME">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("End_Time") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ASSIGNED BY">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label8" runat="server" Text='<%#Eval("SendBY") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="ASSIGNED TO">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label9" runat="server" Text='<%#Eval("SendTo") %>' Width="120"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="STATUS">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("Status") %>' Width="120" BorderStyle="Outset"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                                                                                                                                                                                              
                                             <asp:TemplateField HeaderText="UPDATE">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="updt" runat="server" CssClass="btn" ToolTip="Edit" Font-Bold="true" OnCommand="updt_Command" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gedt.png" Width="40px" Height="32px" />
                                                     <asp:ImageButton ID="lnkdelete" runat="server" CssClass="btn"  ToolTip="Delete"  Font-Bold="true"  OnCommand="lnkdelete_Command1" CommandArgument='<%# Eval("TID").ToString() %>' ImageUrl="~/img/gcls.png" Width="40px" Height="32px" />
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
