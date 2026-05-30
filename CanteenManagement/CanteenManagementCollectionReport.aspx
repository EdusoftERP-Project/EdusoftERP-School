<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false"CodeFile="CanteenManagementCollectionReport.aspx.cs" Inherits="CanteenManagement_CanteenManagementCollectionReport"  %>
    
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Canteen >> Collection Report</span>
    <div class="main-content">
        <div class="container" style="width:auto">
            <div class="row">
                <div class="col-md-12">                    
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;COLLECTION REPORTS
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>                        
                        <div class="container-fluid">                           
                            <div class="row">                             
                                <div class="col-md-12">
                                    <div class="col-md-6">   
                                         <div class="col-md-6">  </div> 
                                              <div class="col-md-6"> 
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenTextStartDate" runat="server" />
                                                <label class="control-label">Start Date</label>                                                  
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="TextStartDate"  ErrorMessage="*" ToolTip="Please Enter Start Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextStartDate" runat="server" CssClass="form-control Datim AruCSS" style="z-index: 10000 !important" autocomplete="off" placeholder="DD/MM/YYYY"></asp:TextBox>

                                            </div>                                      
                                          </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenTextTillDate" runat="server" />
                                                <label class="control-label">Till Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextTillDate" ErrorMessage="*" ToolTip="Please Enter Till Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextTillDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY" ></asp:TextBox>

                                            </div>
                                        </div>
                                        </div>                                                                       
                                    </div>                                   
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Get Data" OnClick="Btn_GetData" />
                                </div>
                            </div>
                                <div class="col-12">
                                    <div style="width: auto; margin: 10px">
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="TID" CellPadding="4" ForeColor="#333333" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center" OnRowDataBound="gvrecords_RowDataBound" EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" CssClass="text-right" Width="25" ></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("Date") %>' style="text-align:left" Width="50" CssClass="text-center"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                             
                                             <asp:TemplateField HeaderText="Bill No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Bill_No") %>'  Width="50" CssClass="text-center"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                               <asp:TemplateField HeaderText="Enrollment No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("Enroll") %>' Width="50" CssClass="text-center"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField> 
                                             <asp:TemplateField HeaderText="Student Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%#Eval("StudentName") %>' Width="200"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                             
                                             <asp:TemplateField HeaderText="Paid Amt.">                                                 
                                                <ItemTemplate>                                                  
                                                   <asp:Label ID="Label5" runat="server" Text='<%# Bind("SubTotalAmount") %>' Width="100"></asp:Label>
                                                    </ItemTemplate>
                                            </asp:TemplateField>    
                                             <asp:TemplateField HeaderText="Payment Mode">                                                 
                                                <ItemTemplate>                                                  
                                                   <asp:Label ID="Label6" runat="server" Text='<%# Bind("PaymentMode") %>' Width="100"></asp:Label>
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
       <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
 <script src="https://code.jquery.com/jquery-1.9.1.js"></script>
<script src="https://code.jquery.com/ui/1.11.0/jquery-ui.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.10/jquery.mask.js"></script>
    <script type="text/javascript">       
        $(document).ready(function () {
            debugger;
            $('.Datim').datepicker({                            
                dateFormat: 'dd/mm/yy',
                defaultDate:"getDate"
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




