<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CanteenFoodMasterEntry.aspx.cs" Inherits="CanteenManagement_CanteenFoodMasterEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
        <div class="container" style="width: 65%;">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>ADD FOOD</b>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='CanteenFoodMasterGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Food Name</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Aru143" ControlToValidate="TextName" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:TextBox ID="TextName" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>


                                        </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Rate</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Aru143" ControlToValidate="TextRate" ErrorMessage="*" ToolTip="Please Enter Rate Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationGroup="Aru143" ControlToValidate="TextRate" ForeColor="Red" ErrorMessage="Please enter a valid number." ValidationExpression="^\d+(\.\d{1,2})?$" ToolTip="Please enter a valid number (e.g., 123.45)" />
                                                <asp:TextBox ID="TextRate" runat="server" CssClass="form-control" autocomplete="off" onkeypress="return isNumberKey(event);"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Quantity</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Aru143" ControlToValidate="TextQuantity" ErrorMessage="*" ToolTip="Please Enter Quantity Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ValidationGroup="Aru143" ControlToValidate="TextQuantity" ForeColor="Red" ErrorMessage="Please enter a valid number." ValidationExpression="^\d+(\.\d{1,2})?$" ToolTip="Please enter a valid number (e.g., 123.45)" />
                                                <asp:TextBox ID="TextQuantity" runat="server" CssClass="form-control" autocomplete="off" onkeypress="return isNumberKey(event);"></asp:TextBox>

                                            </div>


                                        </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Category Name</label>
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Aru143" InitialValue="0" ControlToValidate="ddlCategoryName" ErrorMessage="*" ToolTip="Please Select Category Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlCategoryName" runat="server" class="form-control" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>

                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Status</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Aru143" ControlToValidate="DDLStatus" ErrorMessage="*" ToolTip="Please Select a Status" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="DDLStatus" runat="server" CssClass="form-control" AutoPostBack="false">
                                                    <asp:ListItem Text="Select a Status" Value="" />
                                                    <asp:ListItem Text="Available" Value="Available" />
                                                    <asp:ListItem Text="Non Available" Value="Non Available" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Aru143" runat="server" Text="Submit" OnClick="submit_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">  
        $(document).ready(function () {
        });
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            // Allow only numbers and decimal point
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode !== 46) {
                return false; // Block the key if it's not a number or decimal point
            }
            return true;
        }
    </script>

</asp:Content>
