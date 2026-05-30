<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="AddReceive.aspx.cs" Inherits="Calls_AddReceive"%>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="main-content">
        <div class="container" style="width: 65%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>ADD RECEIVE</b>
                            <button type="button" class="close" data-dismiss="modal" onclick="window.location='../Home/HomPg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label class="control-label">Date</label>
                                            <asp:TextBox ID="TxtDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label class="control-label">Time</label>
                                            <asp:TextBox ID="TxtTime" runat="server" CssClass="form-control timepicker" autocomplete="off" placeholder="HH:MM" MaxLength="5"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label class="control-label">Customer Name</label>
                                            <asp:TextBox ID="TxtName" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TxtName" ErrorMessage="Name is required." ForeColor="Red" Display="Dynamic" />
                                            <asp:RegularExpressionValidator ID="RegexValidatorName" runat="server" ControlToValidate="TxtName" ValidationExpression="^[a-zA-Z0-9\s\-_@.'’]+$" ErrorMessage="Invalid characters allowed." ForeColor="Red" Display="Dynamic" />
                                        </div>
                                        <div class="form-group">
                                            <label class="control-label">Address</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" ControlToValidate="TextTaskName" ErrorMessage="*" ForeColor="Red" Font-Bold="true" />
                                            <asp:TextBox ID="TextTaskName" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" autocomplete="off"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label class="control-label">Contact Number</label>
                                            <asp:TextBox ID="TxtContactNo" runat="server" CssClass="form-control" autocomplete="off" MaxLength="10" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtContactNo" ErrorMessage="Contact number is required" CssClass="text-danger" Display="Dynamic" />
                                            <asp:RegularExpressionValidator ID="RegexValidator1" runat="server" ControlToValidate="TxtContactNo" ValidationExpression="^\d{10}$" ErrorMessage="Enter exactly 10 digits" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                        <div class="form-group">                                           
                                             <label class="control-label" style="font-weight: bold;">Document Type</label>
<asp:RequiredFieldValidator ID="RequiredFieldValidator4" 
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
    AppendDataBoundItems="True" CssClass="form-control"
    style="width: 100%; height: 34px; padding: 6px 12px; font-size: 14px; color: black; background-color: white; border: 1px solid #ccc; border-radius: 4px;">    
</asp:DropDownList>
                                        </div>
                                        <div class="form-group">
                                           
                                            
    <label class="control-label" style="font-weight: bold;">Dispatched By</label>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
        ValidationGroup="Group1" ControlToValidate="ddlDispatchBy" InitialValue="0" 
        ErrorMessage="*" ForeColor="Red" Display="Dynamic" />
    
    <asp:DropDownList ID="ddlDispatchBy" runat="server" CssClass="form-control"
        style="width: 100%; height: 34px; padding: 6px 12px; font-size: 14px; color: black; background-color: white; border: 1px solid #ccc; border-radius: 4px;">        
    </asp:DropDownList>
                                        </div>
                                        <div class="form-group">
                                            <label class="control-label">Consignment Number</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TxtConsignNo" ErrorMessage="*" ForeColor="Red" Font-Bold="true" />
                                            <asp:TextBox ID="TxtConsignNo" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                        </div>
                                        <div class="form-group text-center">
                                            <asp:Button ID="BtnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" ValidationGroup="Group1" OnClick="BtnSubmit_Click" Style="padding: 12px 30px; font-size: 15px; width:120px;" />
                                        </div>
                                    </div>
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
