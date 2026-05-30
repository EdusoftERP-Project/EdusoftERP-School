<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="BillMasterentry.aspx.cs" Inherits="GoodsManagement_BillMasterentry"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>Bill ENTRY</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='BillMaster.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12" style="height: 75px ">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label class="control-label">Bill Date</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="Group1" ControlToValidate="TextBillDate" ErrorMessage="*" ToolTip="Please Enter Bill Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextBillDate" runat="server" CssClass="form-control Datim" autocomplete="off"></asp:TextBox>

                                            </div> 
                                        </div> 
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label class="control-label">Bill NO</label>                                               
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" ControlToValidate="TextBillno" ErrorMessage="*" ToolTip="Please Enter Bill NO" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextBillno" runat="server" CssClass="form-control" Placeholder="Enter Bill No"  autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                       <div class="col-md-4">
                                            <div class="form-group">
                                                <label class="control-label">Shop Name</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlBillName" ErrorMessage="*" ToolTip="Please Select Shop Name" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlBillName" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                    </div>                          
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Submit" OnClick="submit_Click" Style=" width: 100px; margin: 20px; background-color: blueviolet;"/>
                                </div>
                        
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </div>
    <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
  <script type="text/javascript">  
      $(document).ready(function () {         
          $('.Datim').datepicker({
              dateFormat: 'dd/mm/yy',
              defaultDate: "getDate"
          });
          $('.Datim').keypress(function () {
              debugger;
              if ($(this).val().length == 2) {
                  $(this).val($(this).val() + "/");
              } else if ($(this).val().length == 5) {
                  $(this).val($(this).val() + "/");
              }
              else if ($(this).val().length === 10) { return false; }
          });
      });            
  </script>
  
</asp:Content>
