<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="DispatchedMaster.aspx.cs" Inherits="TaskManagement_DispatchedMaster"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<div style="width: 80%; text-align: right; margin-bottom: 15px;">
    <asp:Button 
        ID="btnOk" 
        runat="server" 
        Text="+ Add Dispatch By" 
        CssClass="btn" 
        Style="background-color: #cce5ff; border-color: #99ccff; color: #004085; font-weight: bold; padding: 10px 20px;" 
        OnClientClick="showForm(); return false;" />
</div>




    <div id="formPanel" style="display:none;"  runat="server" visible="false" >
    <div class="main-content">
         <div class="col-md-3">
                       </div>
        <div class="container">
           
            <div class="row">
                 
                <div class="col-md-6">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>DISPATCH MASTER
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="window.location='../Home/HomPg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">    
                                 <div class="col-md-2">  
                                     </div>   
                                <div class="col-md-8">                                                                   
                                    <asp:HiddenField ID="actid" runat="server" />
                                   <asp:Label ID="lblName" runat="server" Text="Name" class="control-label"></asp:Label>
                                    <asp:Label ID="lblDebug" runat="server" ForeColor="Red"></asp:Label>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"  ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />
                                    <asp:TextBox ID="name" runat="server" CssClass="form-control" autocomplete="off" Style="text-transform: none;"></asp:TextBox>                                                                                                         
                                </div>     
                                <br />
                                <div class="col-md-6 text-center">   
                                 <asp:Button ID="submit" class="btn btn-warning   pull-right" runat="server" Text="Submit" OnClick="Button1_Click" />
                                </div>
                                     <div class="col-md-2">   
                                         </div>   
                                
                            </div>
                        </div>
  </div>
                </div>
                
                

            </div>
            
        </div>
         <div class="col-md-3">
                       </div>
    </div>
        </div>

<div style="text-align: center;">
    <div style="display: inline-block; width: 800px;">
        <asp:GridView 
            ID="GridView1" 
            runat="server" 
            Width="100%" 
            AutoGenerateColumns="False" 
            DataKeyNames="Id" 
            CssClass="table table-bordered table-hover" 
            OnRowCommand="GridView1_RowCommand" 
            CellPadding="4" 
            ForeColor="#333333" 
            GridLines="None">

            <AlternatingRowStyle BackColor="White" />

            <Columns>
                <asp:BoundField DataField="Id" HeaderText="SR NO" ReadOnly="True" ItemStyle-Width="50px" HeaderStyle-Width="50px" />
                <asp:BoundField DataField="Name" HeaderText="DISPATCHED BY" ItemStyle-Width="150px" HeaderStyle-Width="150px" />
                <asp:TemplateField HeaderText="ACTIONS" ItemStyle-Width="120px" HeaderStyle-Width="120px">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="btn btn-primary btn-sm" OnClientClick="return confirm('Are you sure to edit?');" />
                        <asp:Button ID="btnDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Are you sure to delete?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

            <EditRowStyle BackColor="#7C6F57" />
            <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#E3EAEB" />
            <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F8FAFA" />
            <SortedAscendingHeaderStyle BackColor="#246B61" />
            <SortedDescendingCellStyle BackColor="#D4DFE1" />
            <SortedDescendingHeaderStyle BackColor="#15524A" />
        </asp:GridView>
    </div>
</div>


  <script type="text/javascript">

  </script>

    <script type="text/javascript">
    function showForm() {
        document.getElementById('formPanel').style.display = 'block';
    }
    </script>



</asp:Content>
