<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="ComplainHandlingComplaintEntryPage.aspx.cs" Inherits="ComplainHandling_ComplainHandlingComplaintEntryPage"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
             <div class="container" style="width: 75%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <b>COMPLAINT ENTRY</b>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='ComplainHandlingComplaintEntryPageGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                                                                
                                          <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="TextDate" ErrorMessage="*" ToolTip="Please Enter Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Time</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1"  ControlToValidate="TextTime" ErrorMessage="*" ToolTip="Please Enter Time" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextTime" runat="server" CssClass="form-control timepicker" autocomplete="off" placeholder="HH:MM" MaxLength="5"></asp:TextBox>

                                            </div>
                                        </div>
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Complainer Name</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" ControlToValidate="TextComplainerName" ErrorMessage="*" ToolTip="Please Enter Complainer Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextComplainerName" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>
                                         <div class="col-md-12">
                                        <div class="form-group">
                                                <label class="control-label">Contact Number</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1"  ControlToValidate="TextContactNo" ErrorMessage="*" ToolTip="Please Enter Contact Number" ForeColor="Red" Font-Bold="true"  ValidationExpression="^\d{10}$" />
                                                <asp:TextBox ID="TextContactNo" runat="server" CssClass="form-control" autocomplete="off" TextMode="Number" onkeypress="CheckLenght(event)"></asp:TextBox>

                                            </div>
                                         </div>
                                         <div class="col-md-12">
                                        <div class="form-group">
                                                <label class="control-label">Remarks about complainer</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextRemarkscomplainer" ErrorMessage="*" ToolTip="Please Enter Remarks about complainer" ForeColor="Red" Font-Bold="true"  />
                                                <asp:TextBox ID="TextRemarkscomplainer" runat="server" CssClass="form-control" autocomplete="off" ></asp:TextBox>

                                            </div>
                                         </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Source</label>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <asp:HiddenField ID="actid" runat="server" />                                              
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlSource" ErrorMessage="*" ToolTip="Please Select Source Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlSource" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-12">
                                       <div class="form-group">
                                                <label class="control-label">Complaint Type</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlComplaintType" ErrorMessage="*" ToolTip="Please Select Complaint Type" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlComplaintType" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-12" >
                                            <div class="form-group">
                                                <label class="control-label">Description</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TextDescription" ErrorMessage="*" ToolTip="Please Enter Description" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextDescription" runat="server" TextMode="MultiLine" Rows="4" style="height:108px;" CssClass="form-control" autocomplete="off"></asp:TextBox>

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
              use24hours: true,
              timeFormat: 'hh:mm',
              interval: 10,             
              defaultTime: '06',              
              maxTime: '11:00pm',
              startTime: '07:00',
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
      function CheckLenght(e) {
          if (e.target.value.length >= 10 && e.keyCode !== 8 && e.keyCode !== 46) {
              e.preventDefault();
          }
      }
  </script>
  
</asp:Content>
