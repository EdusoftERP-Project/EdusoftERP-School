<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="Dispatchmaster.aspx.cs" Inherits="TaskManagement_Documentmaster"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='DispatchedMaster.aspx'" style="font-size: 35px; margin-top: -10px">
                              <%--  <span aria-hidden="true">&times;</span>--%>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">    
                                 <div class="col-md-2">  
                                     </div>   
                                <div class="col-md-8">                                                                   
                                    <asp:HiddenField ID="actid" runat="server" />
                                   <asp:Label ID="lblName" runat="server" Text="Name" class="control-label"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"  ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />
                                    <asp:TextBox ID="name" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>                                                                                                         
                                </div>                             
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
  <script type="text/javascript">

  </script>
</asp:Content>
