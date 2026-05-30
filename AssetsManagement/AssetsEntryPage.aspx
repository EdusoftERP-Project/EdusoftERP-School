<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="AssetsEntryPage.aspx.cs" Inherits="AssetsManagement_AssetsEntryPage"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>ASSETS ENTRY</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='AssetsEntryGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                          
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Asset Name</label>                                               
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" ControlToValidate="TextAssetName" ErrorMessage="*" ToolTip="Please Enter Urgency" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextAssetName" runat="server" CssClass="form-control" Placeholder="Asset Name"  autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                          <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Asset No</label>                                              
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="TextAssetNo" ErrorMessage="*" ToolTip="Please Enter Asset No" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextAssetNo" runat="server" CssClass="form-control" Placeholder="Asset No"   autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Quantity</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" ControlToValidate="TextQuantity" ErrorMessage="*" ToolTip="Please Enter Quantity" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextQuantity" runat="server" CssClass="form-control" Placeholder="Quantity"  autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Asset Serial No</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="Group1" ControlToValidate="TextSerialNo" ErrorMessage="*" ToolTip="Please Enter Specification" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextSerialNo" runat="server" CssClass="form-control" Placeholder="Serial No"  autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div> 
                                         <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Location</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlLocation" ErrorMessage="*" ToolTip="Please Select Location" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlLocation" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                         <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Category</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlCategory" ErrorMessage="*" ToolTip="Please Select Category" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlCategory" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12"><div class="form-group">
                                                <label class="control-label">Custodian</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlStaffName" ErrorMessage="*" ToolTip="Please Select Staff Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlStaffName" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                            
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Asset Type</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlAssetType" ErrorMessage="*" ToolTip="Please Select Asset Type" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlAssetType" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Amount</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="Group1" ControlToValidate="TextAmount" ErrorMessage="*"  ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextAmount" runat="server" CssClass="form-control" autocomplete="off"  Text="0"></asp:TextBox>

                                            </div>
                                        </div>
                                         <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Purchase Date</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="Group1" ControlToValidate="TextPurchaseDate" ErrorMessage="*" ToolTip="Please Enter Purchase Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextPurchaseDate" runat="server" CssClass="form-control Datim" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div> 
                                         <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Warranty Date</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="Group1" ControlToValidate="TextWarrantyDate" ErrorMessage="*" ToolTip="Please Enter Warranty Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextWarrantyDate" runat="server" CssClass="form-control Datim" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div> 
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Specification</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TextSpecification" ErrorMessage="*" ToolTip="Please Enter Specification" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextSpecification" runat="server" CssClass="form-control" Placeholder="E.g.description"  autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>                                        
                                    </div>                                   
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Submit" OnClick="submit_Click" />
                                </div>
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
