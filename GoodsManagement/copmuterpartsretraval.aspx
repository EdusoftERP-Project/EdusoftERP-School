<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="copmuterpartsretraval.aspx.cs" Inherits="GoodsManagement_copmuterpartsretraval"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
         <div class="col-md-3">
                       </div>
        <div class="container">
           
            <div class="row">
                 
                <div class="col-md-6;" style=" width: 92%; margin-left: 10px;">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading" style="background-color: lightgray;">
                            <<%--i class="fa fa-external-link-square"></i><b style="font-size: 15px;">RETRIVAL OF THE COMPUTER PARTS </b>--%>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='goodsMaster.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row" style="padding: 10px;">    
                                 <div class="col-md-2">  
                                     </div>   
                                <div class="col-md-8"> 
                                    <br />
                                    <asp:HiddenField ID="actid" runat="server" />
                                   <asp:Label ID="lblName" runat="server"  class="control-label" Style="position: absolute; right: 750px;width: 100px;top: 25px;" ><b>Serial Number </b></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"  ControlToValidate="Textserial" ErrorMessage="*" ToolTip="Please Enter Serial Number " ForeColor="Red" Font-Bold="true" style="position: absolute;right: 640px;width: 100px;top: 25px;" />
                                    <asp:TextBox ID="Textserial" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox> 
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                                                                                        
                                </div>                             
                                <div class="col-md-6 text-center">   
                                 <asp:Button ID="submit" class="btn btn-warning   pull-right" runat="server" Text="Submit" OnClick="Btn_GetData" style="background-color: dodgerblue; font-size: 17px; margin: 10px; position: relative; left: 80px; "/>
                               </div>
                        </div>

                    </div>
                </div>
                
            </div>
            

                                </div>
                                    <div class="container-fluid">                           
                            <div class="row">
                                <div class="col-12">
                                <div style="width: 93%; height: 100%;  margin-left: 5px;">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="ID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging1" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px; text-transform: uppercase;"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>                                                                                                                              
                                            <asp:TemplateField HeaderText="PART NAME">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpartname" runat="server" Text='<%#Eval("Parts_Name") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                            <asp:TemplateField HeaderText="MODEL NAME">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblmodel" runat="server" Text='<%#Eval("Model_Name") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 

                                            <asp:TemplateField HeaderText="PURCHASE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpdate" runat="server" Text='<%#Eval("Purchase_Date") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="WARRANTY DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblwarranty" runat="server" Text='<%#Eval("Last_Warranty_Date") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="WARRANTY PEROID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblwarranty" runat="server" Text='<%#Eval("Warranty_Priods") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BILL NO.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblbillno" runat="server" Text='<%#Eval("BillNO") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="SHOP NAME">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblshop" runat="server" Text='<%#Eval("Shop_Name") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="RATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblrate" runat="server" Text='<%#Eval("Rate") %>' Width="120" style="text-transform: uppercase;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                                                     </Columns>
                                        <EditRowStyle BackColor="#214072" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
                                       <%-- <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            </div>
                        </div>  
                                
                            
        </div>
         <div class="col-md-3">
                       </div>
    </div>
  <script type="text/javascript">

  </script>
</asp:Content>
