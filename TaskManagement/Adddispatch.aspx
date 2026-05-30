<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="Adddispatch.aspx.cs" Inherits="TaskManagement_Adddispatch"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container" style="width: 65%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>Add Dispatch</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='TaskAssignEntryGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                               <%-- <span aria-hidden="true">&times;</span>--%>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                          
                                         <div class="col-md-6">
                                           <div class="form-group">
                                                    <label class="control-label">Date</label><asp:RequiredFieldValidator  ID="RequiredFieldValidatorDate"  runat="server" ValidationGroup="Group1"  ControlToValidate="txtDateTime"  ErrorMessage="*"  />
    
                                                     <asp:TextBox  ID="txtDateTime"  runat="server" CssClass="form-control" TextMode="Date"> </asp:TextBox>
                                           </div>

                                        </div>
                                          <div class="col-md-6">
                                           <div class="form-group">
                                                <label class="control-label">Time</label><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="txtTaskTime" ErrorMessage="*"  />
                                               <asp:TextBox  ID="txtTaskTime"  runat="server" CssClass="form-control timepicker"  autocomplete="ON"   placeholder="HH:mm"> </asp:TextBox>
                                            </div>
                                        </div>
                            
                                        <div class="col-md-12">
                                           <div class="form-group">
                                                   <label class="control-label">Customer Name</label>
                                                   <asp:RequiredFieldValidator ID="RequiredFieldValidatorCustomerName"  runat="server"  ValidationGroup="Group1"   ControlToValidate="txtCustomerName"  ErrorMessage="*"  />
                                                   
                                                 <%--  <asp:RegularExpressionValidator ID="RegexCustomerName" runat="server"  ControlToValidate="txtCustomerName" ValidationGroup="Group1"ErrorMessage="Only letters allowed"  ValidationExpression="^[a-zA-Z\s]+$" />--%>
                                                   <asp:TextBox ID="txtCustomerName"  runat="server"  CssClass="form-control" autocomplete="off" placeholder="Enter customer name"></asp:TextBox>
                                            </div>
                                            
                                        </div>
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Address</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" ControlToValidate="Textaddress" ErrorMessage="*" ToolTip="Please Enter Task Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="Textaddress" runat="server" CssClass="form-control" autocomplete="off" TextMode="MultiLine" Rows="5" Columns="40" ></asp:TextBox>
                                                

                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                           <div class="form-group">
    <label class="control-label">Contact No</label>

    <asp:HiddenField ID="HiddenField1" runat="server" />
    <asp:HiddenField ID="actid" runat="server" />


    <asp:RequiredFieldValidator ID="RequiredFieldValidatorContactNo"  runat="server" ControlToValidate="txtContactNo" ErrorMessage="Contact number is required" ForeColor="Red" ValidationGroup="Group1" Display="Dynamic" />

  
<%--    <asp:RegularExpressionValidator ID="RegexContactNo" runat="server" ControlToValidate="txtContactNo" ErrorMessage="Enter a valid 10-digit number" ValidationGroup="Group1" ForeColor="Red" Display="Dynamic"validationExpression="^\d{10}$" />--%>

 <asp:TextBox ID="txtContactNo" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter Contact Number" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox>
</div>
                                        
                                      <div class="form-group" style="margin-bottom: 15px;">
    <label class="control-label" style="font-weight: bold;">Document Type</label>
<asp:RequiredFieldValidator ID="RequiredFieldValidator5" 
    runat="server" 
    ValidationGroup="Group1" 
    ControlToValidate="ddlDocumentType" 
    InitialValue="0" 
    ErrorMessage="*" 
    ForeColor="Red" 
    Display="Dynamic" />

<asp:DropDownList 
    ID="ddlDocumentType" 
    runat="server"
    AppendDataBoundItems="True"
    style="width: 100%; height: 34px; padding: 6px 12px; font-size: 14px; color: black; background-color: white; border: 1px solid #ccc; border-radius: 4px;">
    <asp:ListItem Text="--Select--" Value="0" />
</asp:DropDownList>

</div>
                                   <div class="form-group" style="margin-bottom: 15px;">
    <label class="control-label" style="font-weight: bold;">Dispatched By</label>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
        ValidationGroup="Group1" ControlToValidate="ddlDispatchedBy" InitialValue="0" 
        ErrorMessage="*" ForeColor="Red" Display="Dynamic" />
    
    <asp:DropDownList ID="ddlDispatchedBy" runat="server"
        style="width: 100%; height: 34px; padding: 6px 12px; font-size: 14px; color: black; background-color: white; border: 1px solid #ccc; border-radius: 4px;">
        <asp:ListItem Text="--Select--" Value="0" />
    </asp:DropDownList>
</div>
   
                                            </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Consignment No</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="Textconsignment" ErrorMessage="*" ToolTip="Please Enter Task Details"  />
                                                <asp:TextBox ID="Textconsignment" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>                                        
                                    </div>                                   
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="Button" class="btn btn-primary"  runat="server" Text="Submit" OnClick="submit_Click" />
                                   
<asp:HiddenField ID="HiddenField2" runat="server" />
                               
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                 </div>
            </div>
        </div>
    

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
<link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.css">
<script src="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.js"></script>
    <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
  <script type="text/javascript">  
      $(document).ready(function () {
         // $('input.timepicker').timepicker({});
         
      });

      $('.timepicker').timepicker({
          timeFormat: 'hh:mm ', // 12-hour format with AM/PM
          interval: 10,
          dynamic: false,
          dropdown: true,
          scrollbar: true
      });

      // Set current time (rounded to nearest 10 minutes) in 12-hour format
      var now = new Date();
      var minutes = now.getMinutes();
      var roundedMinutes = Math.round(minutes / 10) * 10;
      if (roundedMinutes === 60) {
          now.setHours(now.getHours() + 1);
          roundedMinutes = 0;
      }
      now.setMinutes(roundedMinutes);

      // Format time as hh:mm AM/PM
      var hours = now.getHours();
      var minutes = now.getMinutes();
      var ampm = hours >= 12 ? 'PM' : 'AM';
      hours = hours % 12;
      hours = hours ? hours : 12; // 0 becomes 12
      minutes = minutes < 10 ? '0' + minutes : minutes;
      var currentTime = hours + ':' + minutes + ' ' + ampm;

      $('.timepicker').timepicker('setTime', currentTime);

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
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            // Only allow number keys (0–9)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            return true;
        }
    </script>
  
</asp:Content>
