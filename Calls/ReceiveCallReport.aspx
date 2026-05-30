<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ReceiveCallReport.aspx.cs" Inherits="ReceiveCallReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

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
    <div class="main-content">
        <div class="container" style="width:80%">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;RECEIVE CALL REPORT
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='../Home/Hompg.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <br />
                        <div class="container-fluid">                           
                            <div class="row">                             
                                <div class="col-md-12">
                                    <div class="col-md-6">   
                                         <div class="col-md-6">  </div> 
                                              <div class="col-md-6"> 
                                            <div class="form-group">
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
                                                <label class="control-label">Till Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextTillDate" ErrorMessage="*" ToolTip="Please Enter Till Date" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextTillDate" runat="server" CssClass="form-control Datim" autocomplete="off" placeholder="DD/MM/YYYY" ></asp:TextBox>

                                            </div>
                                        </div>
                                        </div>                                                                       
                                    </div> 
                            </div>       
                                </div>


                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Get Data" OnClick="Btn_GetData" />
                                </div>
                            </div>
                             
                            </div>
                        </div>
                    </div>
               <div class="col-12">
                                    <div style="width: auto; margin: 10px">
                                          <asp:GridView ID="GridView1" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="ID"
        AllowPaging="True"
        OnPageIndexChanging="GridView1_PageIndexChanging"
        OnRowEditing="GridView1_RowEditing"
        OnRowUpdating="GridView1_RowUpdating"
        OnRowCancelingEdit="GridView1_RowCancelingEdit"
        OnRowDeleting="GridView1_RowDeleting"
        CssClass="table table-bordered table-hover"
        HeaderStyle-BackColor="#003366" 
        HeaderStyle-ForeColor="White" 
        HeaderStyle-Font-Bold="True" OnRowDataBound="GridView1_RowDataBound"
        HeaderStyle-Height="40px">

        <Columns>
            <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="ContactNo" HeaderText="Contact No"/>
            <asp:BoundField DataField="DateEntered" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True" />
            <asp:BoundField DataField="TimeEntered" HeaderText="Time" ReadOnly="True" />
            <asp:BoundField DataField="Type" HeaderText="Type" />
            <asp:BoundField DataField="Regarding" HeaderText="Regarding" />
            <asp:BoundField DataField="ForWhom" HeaderText="For Whom" />

            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>

                                    </div>
                                </div>
                </div>
            </div>
   
    <%-- JS + jQuery + UI libraries --%>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css" rel="stylesheet" />


        <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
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
        //Aru Add
        $(window).bind("pageshow", function () {
            $("#TextStartDate").val("");
            $("#TextTillDate").val("");
        });
         //Aru End


       </script>   
</asp:Content>
