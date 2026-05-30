<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TutorialsMaster.aspx.cs" Inherits="Tutorials_TutorialsMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
        
        <div class="container">

            <div class="row">

                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>Tutorial Master
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='TutorialsMasterGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-2">
                                </div>
                                <%--<div class="col-md-8">                                                                   
                                    <asp:HiddenField ID="actid" runat="server" />
                                   <asp:Label ID="lblName" runat="server" Text="Name" class="control-label"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"  ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />
                                    <asp:TextBox ID="name" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>                                                                                                         
                                </div>--%>
                                <div class="col-md-8">
                                    <div class="row">
                                        <div class="col-md-12" style="margin-top: 5%">
                                            <div class="col-md-2">
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:Label ID="lblName" runat="server" Text="Title" class="control-label"></asp:Label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />
                                            </div>
                                            <div class="col-md-10">
                                                <asp:TextBox ID="name" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2">
                                </div>
                                <div class="col-md-8">
                                    <div class="row">
                                        <div class="col-md-12" style="margin-top: 5%">
                                            <div class="col-md-2">
                                                <asp:HiddenField ID="HiddenField2" runat="server" />
                                                <asp:Label ID="Label2" runat="server" Text="Description" class="control-label"></asp:Label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />

                                            </div>
                                            <div class="col-md-10">
                                                <asp:TextBox ID="txtSubName" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-2">
                                </div>

                                <div class="col-md-8">
                                    <div class="row">
                                        <div class="col-md-12" style="margin-top: 5%">
                                            <div class="col-md-2">
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <asp:Label ID="Label1" runat="server" Text="URL" class="control-label"></asp:Label>
                                                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="name" ErrorMessage="*" ToolTip="Please Enter Name" ForeColor="Red" Font-Bold="true" />

                                            </div>
                                            <div class="col-md-10">
                                                <asp:TextBox ID="txtURL" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>


                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 text-center" style="margin-top: 1%;">
                                    <asp:Button ID="Submit" class="btn btn-warning   pull-right" runat="server" Text="Submit" OnClick="Button1_Click" />
                                </div>
                            </div>
                        </div>

                    </div>
                </div>

            </div>

        </div>
      
    </div>
    <script type="text/javascript">

</script>
</asp:Content>
