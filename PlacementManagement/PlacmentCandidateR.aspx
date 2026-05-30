<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PlacmentCandidateR.aspx.cs" Inherits="PlacementManagement_PlacmentCandidateR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
    <style>
        td {
            font-size: 15px;
        }

        .cssPager td {
            padding-left: 4px;
            padding-right: 4px;
            text-align: -webkit-left;
            font-size: 20px;
            background-color: #214072;
            color: #fff;
        }

        .modal4 {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 9999;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }

        #divImage {
            display: none;
            z-index: 99999;
            position: fixed;
            top: 50px;
            left: 0;
            background-color: White;
            height: 260px;
            width: 500px;
            padding: 3px;
            border: solid 1px black;
        }

        .AruCSS {
            z-index: 1000 !important;
        }
    </style>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Placement >> Placed Candidates </span>--%>
    <div class="main-content">
        <div class="container" style="width: auto">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;PLACED CANDIDATES
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div class="col-md-6"></div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenTextStartDate" runat="server" />
                                                <label class="control-label">Start Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="TextStartDate" ErrorMessage="*" ToolTip="Please Enter Start Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextStartDate" runat="server" CssClass="form-control Datim AruCSS" Style="z-index: 10000 !important" autocomplete="off" placeholder="DD/MM/YYYY"></asp:TextBox>

                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Organisation Name</label>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlOrganisationName" ErrorMessage="*" ToolTip="Please Select Organisation Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlOrganisationName" runat="server" class="form-control" OnSelectedIndexChanged="DDLTextChanged" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>

                                        </div>
                                        <div class="col-md-6">
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <asp:HiddenField ID="HiddenTextTillDate" runat="server" />
                                                    <label class="control-label">Till Date</label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextTillDate" ErrorMessage="*" ToolTip="Please Enter Till Date" ForeColor="Red" Font-Bold="true" />
                                                    <asp:TextBox ID="TextTillDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY"></asp:TextBox>

                                                </div>
                                                <div class="form-group">
                                                    <label class="control-label">Department</label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlDepartmentName" ErrorMessage="*" ToolTip="Please Select Department Name" ForeColor="Red" Font-Bold="true" />
                                                    <asp:DropDownList ID="ddlDepartmentName" runat="server" class="form-control" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" runat="server" Text="Get Data" OnClick="Btn_GetData" />
                                </div>
                            </div>
                            <div class="col-12">
                                <div style="width: auto; margin: 10px">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True" OnPageIndexChanging="OnPageIndexChanging" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" Style="margin-left: 5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Date") %>' Style="text-align: left" Width="100"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Applicant Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%#Eval("Applicant_Name") %>' Width="250"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Organisation Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("Organisation_Name") %>' Width="250"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Department">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("Department_Name") %>' Width="150"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                           
                                        </Columns>
                                        <EditRowStyle BackColor="#214072" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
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
    <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css' rel='stylesheet'>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
    <script type="text/javascript">       
        $(document).ready(function () {
            debugger;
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
        })
    </script>
</asp:Content>




