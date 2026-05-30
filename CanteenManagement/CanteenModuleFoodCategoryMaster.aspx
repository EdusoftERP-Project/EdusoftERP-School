<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="CanteenModuleFoodCategoryMaster.aspx.cs" Inherits="CanteenManagement_CanteenModuleFoodCategoryMaster"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Canteen Management >> Create Food Category</span>
    <div class="main-content">
             <div class="container" style="width: auto;">
            <div class="row">
                <div class="col-md-12">                   
                    <center style="text-align: end;">               
                        <asp:Button ID="Button2" data-dismiss="modal" class="btn btn-primary" data-toggle="modal" data-target="#myModal" style="text-align: end;" runat="server" Text="+ ADD FOOD CATEGORY"/> 
                    </center>
                    <div class="panel panel-default">
                        <div class="panel-heading">                            
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>FOOD CATEGORY MASTER</B>                                                
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-12">
                                <div style="width: auto; padding:9px">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                           <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"/>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Category Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Name") %>' Width="300"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>  
                                             <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                  <asp:Label ID="Label2" runat="server" Text='<%# Eval("StatusName") %>' ForeColor='<%# Eval("StatusName").ToString().ToLower() == "available" ? System.Drawing.Color.Green : System.Drawing.Color.Red %>' Width="150"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>  
                                             <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="AATID" runat="server" Value='<%#Eval("TID")%>'/>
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
                                    <div>
   <!-- Modal -->
    <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-ms">
            <!-- Modal content-->
            <div class="modal-content modal-ms">
                <div class="modal-header">                
                     <asp:Button ID="Button3" data-dismiss="modal" Font-Bold="true" class="close" runat="server" Text="&times;"/>   
                    <h4 class="modal-title" style="font-family:bold">
                        + Add Food Category</h4>
                </div>
                <div class="modal-body">
                     <label class="control-label">Category Name</label>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Aru143" ControlToValidate="TextModuleName" ErrorMessage="*" ToolTip="Please Enter Module Name" ForeColor="Red" Font-Bold="true" />
                     <asp:TextBox ID="TextModuleName" runat="server" CssClass="form-control" autocomplete="off" Text=""></asp:TextBox>
                </div>
                <div class="modal-body">
                    <label class="control-label">Status</label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Aru143" ControlToValidate="DDLStatus" ErrorMessage="*" ToolTip="Please Select a Status" ForeColor="Red" Font-Bold="true" />
                    <asp:DropDownList ID="DDLStatus" runat="server" CssClass="form-control" AutoPostBack="false">
                        <asp:ListItem Text="Select a Status" Value="" />
                        <asp:ListItem Text="Available" Value="Available" />
                        <asp:ListItem Text="Non Available" Value="Non Available" />
                    </asp:DropDownList>
                </div>

                <div class="modal-footer">             
                     <asp:Button ID="btnSave" class="btn btn-success" ValidationGroup="Aru143" runat="server" Text="Save" OnClick="submit_Click"/>                                    
                     <asp:Button ID="Button1" data-dismiss="modal" class="btn btn-info" runat="server" Text="Close" OnClientClick="return false;"/>                  
                </div>
            </div>
        </div>
    </div>   </div>    </div>              </div>                                       
                            </div>
                        </div>  </div>    </div>    </div>  
                    </div>
               
  <script type="text/javascript">  
      $(document).ready(function () {         
      });
      function openModal() {
          $('[id*=myModal]').modal('show');
      }      
  </script>  
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.0.1/js/bootstrap.min.js"></script>     
</asp:Content>
