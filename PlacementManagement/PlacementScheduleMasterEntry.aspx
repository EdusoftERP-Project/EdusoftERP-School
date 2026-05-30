<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="PlacementScheduleMasterEntry.aspx.cs" Inherits="PlacementManagement_PlacementScheduleMasterEntry"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container" style="width: 65%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>SCHEDULE DATE</B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='PlacementScheduleMasterGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                          
                                         <div class="col-md-12">
                                              <div class="form-group">
                                                <label class="control-label">Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextDate" ErrorMessage="*" ToolTip="Please Enter Task Due Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY" ></asp:TextBox>

                                            </div>
                                            
                                        </div>
                                          <div class="col-md-6">
                                               <div class="form-group">
                                                <label class="control-label">Start Time</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1"  ControlToValidate="TextStartTime" ErrorMessage="*" ToolTip="Please Enter Start Time" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextStartTime" runat="server" CssClass="form-control timepicker" autocomplete="off" placeholder="HH:MM" MaxLength="5"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                             <div class="form-group">
                                                <label class="control-label">End Time</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="Group1" ControlToValidate="TextEndTime" ErrorMessage="*" ToolTip="Please Enter End Time" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextEndTime" runat="server" CssClass="form-control timepicker" autocomplete="off" placeholder="HH:MM" MaxLength="5"></asp:TextBox>

                                            </div>
                                           
                                        </div>                                        
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Organisation Name</label>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <asp:HiddenField ID="actid" runat="server" />                                             
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlOrganisationName" ErrorMessage="*" ToolTip="Please Select Urgency Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlOrganisationName" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-12">
                                           <div class="form-group">
                                                <label class="control-label">Department</label>
                                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlDepartmentName" ErrorMessage="*" ToolTip="Please Select Staff Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlDepartmentName" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>--%>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server" ValidationGroup="Group1" ControlToValidate="TextDepartmentName" ErrorMessage="*" ToolTip="Please Enter Department Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextDepartmentName" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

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
          $('.timepicker').timepicker({
              use24hours: false, // Set to false for AM/PM
              timeFormat: 'hh:mm a', // Use 'a' for AM/PM
              interval: 10,
              defaultTime: '06:00 AM', // Default time with AM/PM
              maxTime: '11:59 PM', // Use AM/PM format
              startTime: '07:00 AM', // Start time with AM/PM
              dynamic: false,
              dropdown: true,
              scrollbar: true
          });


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
