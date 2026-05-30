<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="AddReceiveCall.aspx.cs" Inherits="AddReceiveCall"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">




    </script>
    <div class="main-content">
             <div class="container" style="width: 65%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>ADD RECEIVE CALL</B>
                           <%-- <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='TaskAssignEntryGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>--%>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">                                                                                                                          
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Date</label>
                                                <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY" ></asp:TextBox>
                                            </div>
                                        </div>
                                          <div class="col-md-6">
                                            <div class="form-group">
    <label class="control-label">Name</label>
    <asp:TextBox ID="TxtName" runat="server" CssClass="form-control" autocomplete="off" ></asp:TextBox>
    
    <!-- Required Field Validator -->
    <asp:RequiredFieldValidator 
        ID="RequiredFieldValidator2" 
        runat="server" 
        ControlToValidate="TxtName" 
        ErrorMessage="Name is required." 
        ForeColor="Red" 
        Display="Dynamic" />
    
    <!-- Regular Expression Validator (Allow letters, numbers, spaces, and some special characters) -->
   <asp:RegularExpressionValidator 
    ID="RegexValidatorName" 
    runat="server" 
    ControlToValidate="TxtName" 
    ValidationExpression="^[a-zA-Z0-9\s\-_@.'’]+$" 
    ErrorMessage="Invalid characters. Only letters, numbers, spaces, and basic special characters (- _ @ . ') are allowed." 
    ForeColor="Red" 
    Display="Dynamic" />

</div>

                                        </div>
                                        <div class="col-md-6">
                                           <div class="form-group">
    <label class="control-label">Contact Number</label>
    <asp:TextBox ID="TxtContactNo" runat="server" CssClass="form-control" autocomplete="off" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox>

    <!-- Required field -->
    <asp:RequiredFieldValidator 
        ID="RequiredFieldValidator1" 
        runat="server" 
        ControlToValidate="TxtContactNo" 
        ErrorMessage="Contact number is required" 
        CssClass="text-danger" 
        Display="Dynamic" />

    <!-- Must be exactly 10 digits -->
    <asp:RegularExpressionValidator 
        ID="RegexValidator1" 
        runat="server" 
        ControlToValidate="TxtContactNo"
        ValidationExpression="^\d{10}$" 
        ErrorMessage="Enter exactly 10 digits" 
        CssClass="text-danger" 
        Display="Dynamic" />
</div>

                                        </div>
                                         <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Regarding</label>
                                                <asp:TextBox ID="TxtRegarding" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Time</label>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" ControlToValidate="TextUrgency" ErrorMessage="*" ToolTip="Please Enter Urgency" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextUrgency" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>--%>

                                                <asp:TextBox ID="TxtTime" runat="server" CssClass="form-control" autocomplete="off" placeholder="HH:MM" MaxLength="5"></asp:TextBox>
                                            </div>
                                        </div>
                                        
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Type</label>
                                                <asp:DropDownList ID="DropDownType" runat="server" CssClass="form-control">
        <asp:ListItem Text="-- Select Type --" Value="" />
        <asp:ListItem Text="Receive Call" Value="0" />
        <asp:ListItem Text="Out Call" Value="1" />
      
        </asp:DropDownList>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">For Whom</label>
                                                  <asp:TextBox ID="ForWhom" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>  
                                    
                                   
                                    </div>                                   
                                </div>
                                <div class="col-md-12 text-center">
<asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="BtnSubmit_Click" />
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
    // Set current date in dd/mm/yyyy format
    const today = new Date();
    const dd = String(today.getDate()).padStart(2, '0');
    const mm = String(today.getMonth() + 1).padStart(2, '0'); // January is 0
    const yyyy = today.getFullYear();
    const formattedDate = dd + '/' + mm + '/' + yyyy;
    $('.Datim').val(formattedDate);

    // Set current time in hh:mm format
    const hours = String(today.getHours()).padStart(2, '0');
    const minutes = String(today.getMinutes()).padStart(2, '0');
    const formattedTime = hours + ':' + minutes;
    $('#<%= TxtTime.ClientID %>').val(formattedTime);

    // Timepicker setup
    $('.timepicker').timepicker({
        use24hours: true,
        timeFormat: 'HH:mm',
        interval: 10,
        defaultTime: formattedTime,
        maxTime: '23:59',
        startTime: '00:00',
        dynamic: false,
        dropdown: true,
        scrollbar: true
    });

    // Datepicker setup
    $('.Datim').datepicker({
        dateFormat: 'dd/mm/yy',
        defaultDate: "getDate"
    });

    // Auto-slash for date typing
    $('.Datim').keypress(function () {
        if ($(this).val().length === 2 || $(this).val().length === 5) {
            $(this).val($(this).val() + "/");
        } else if ($(this).val().length === 10) {
            return false;
        }
    });
});

     
  </script>
  
</asp:Content>
