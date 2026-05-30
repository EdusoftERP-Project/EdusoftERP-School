<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="goodsmasterentry.aspx.cs" Inherits="GoodsManagement_goodsmasterentry"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
         <div class="col-md-3">
                       </div>
        <div class="container">
           
            <div class="row">
                 
                <div class="col-md-6;" style="width: 800px; margin-left: 190px;">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading" style="background-color: lightgray">
                            <i class="fa fa-external-link-square"></i><b style="font-size: 15px;">Goods Entry </b>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='goodsMaster.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">    
                                 <div class="col-md-2">  
                                     </div>   
                                <div class="col-md-8">                                                                   
                                    <asp:HiddenField ID="actid" runat="server" />
                                   <asp:Label ID="lblName" runat="server"  class="control-label"><b>Goods Name </b></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"  ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />
                                    <asp:TextBox ID="name" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox> 
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                                                                                        
                                </div>                             
                                <div class="col-md-6 text-center">   
                                 <asp:Button ID="submit" class="btn btn-warning   pull-right" runat="server" Text="Submit" OnClick="Button1_Click" style="background-color: blueviolet; font-size: 17px; margin: 10px; position: relative; left: 80px; "/>
                               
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
