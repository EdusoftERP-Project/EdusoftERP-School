<%@ Page Language="C#" MasterPageFile="~/MasterF/MAIL.master" AutoEventWireup="true"
    CodeFile="Send_by_Group_Mail.aspx.cs" Inherits="SMS_Send_by_Group"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript" language="javascript">


        function btnClear_Click() {
            $('#<%= txtmessage.ClientID %>')[0].value = "";
            $('#<%= txtSubject.ClientID %>')[0].value = "";

        }
        $(document).ready(function() {

            $('#txtgroupname').bind('keyup', function(e) {
                if ($('#txtgroupname')[0].value != "") {
                    if ($('#txtgroupname')[0].value.length >= 1) {
                        fngetGroupName($('#txtgroupname'));
                    }
                }
            });

            $('#txtgroupname').keypress(function(e) {
                if ($('#txtgroupname')[0].value != "") {
                    if ($('#txtgroupname')[0].value.length >= 1) {
                        var key = e.which;
                        if (key == 13)  // the enter key code
                        {
                            // alert("data" + $('#txtgroupname')[0].value);
                            $('#<%= txtemail.ClientID %>')[0].value = "";
                            $('#<%= txtmessage.ClientID %>')[0].value != "";
                            getSelectedGroups($('#txtgroupname')[0].value, 0);
                            return false;
                        }
                    }
                }
            });
        });
        function getSelectedGroups(data, id) {
            // alert("getgroup" + id + "  data: " + data);
            $('#<%= txtSubject.ClientID%>').focus();
            $.ajax({
                type: "POST",
                url: "Send_by_Group_Mail.aspx/getGroups",
                data: "{groupname:'" + data + "',id:" + id + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //alert("ss" + msg.d);
                    $('#<%= txtemail.ClientID %>')[0].value = "";
                    $('#<%= lblgroupsname.ClientID%>').val('');
                    for (var z = 0; z < msg.d.length; z++) {
                        var id = msg.d[z].GroupId1;
                        var name = msg.d[z].GroupName1;


                        if (z > 0) {
                            var name1 = $('#<%= lblgroupsname.ClientID%>').text();
                            $('#<%= lblgroupsname.ClientID%>').text(name1 + "," + name);
                        }
                        else {

                            $('#<%= lblgroupsname.ClientID%>').text(name);

                        }

                        getEmail(id);
                    }

                },
                error: function(err) {
                    jAlert('Error Description:' + err, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }

        function getEmail(id) {

            //            var ListDetails1 = [

            //                $('#hiddenBatchID')[0].value,
            //                  srttime,
            //                 endtime
            //               ];

            //            var jsonText1 = JSON.stringify({ ilist: ListDetails1 });
           // alert("eamil" + id);

            $.ajax({
                type: "POST",
                url: "Send_by_Group_Mail.aspx/GetEmailId",
                data: "{id:" + id + "}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    // alert("" + msg.d[0]);
                    for (var z = 0; z < msg.d.length; z++)
                        $('#<%= txtemail.ClientID %>')[0].value = $('#<%= txtemail.ClientID %>')[0].value + LTrim(RTrim(msg.d[z]));


                },
                error: function(e) {
                    jAlert('Loading Error' + e, 'Error Message', function(r) { del('TimeTable'); $('#txtgroupname').focus(); });
                }
            });
        }
        function fngetGroupName(control) {
            // alert ("aa");
            $.ajax({
                type: "POST",
                url: "Group_master.aspx/GetGroupName",
                data: "{groupname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //alert("ss" + msg.d);
                    $("#txtgroupname").autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtgroupname')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#hiddentgroupid')[0].value = LTrim(RTrim(loc_array[1]));

                            //alert( "ID "+$('#hiddentext')[0].value);
                            //                            $('#txtgroupname')[0].value = loc_array[0];
                            getSelectedGroups($('#txtgroupname')[0].value, $('#hiddentgroupid')[0].value);
                            return false;


                        }

                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        } 
        
        
    
        
    </script>

    <input type="hidden" id="hiddentgroupid" enableviewstate="true" />
    <div align="center">
        <div class="well">
            <table style="width: 83%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
                <tr>
                    <td align="center" style=" font-family:Book Antiqua; font-size:medium;">
                        &nbsp;&nbsp; <b>Select Group</b>
                        <%--<asp:DropDownList ID="ddlGroup" runat="server" 
         
                     class="btn dropdown-toggle btn-default btn-lg" 
                     DataSourceID="GroupSource" DataTextField="GroupName" 
                     DataValueField="GroupId" 
                     onselectedindexchanged="ddlGroup_SelectedIndexChanged" 
                     ondatabound="ddlGroup_DataBound">                      
        <asp:ListItem Value="Self_Email_Address">Student Email</asp:ListItem>
        <asp:ListItem Value="Father_Email_Address">Father&#39;s Email</asp:ListItem>
        <asp:ListItem Value="Mother_Email_Address">Mother&#39;s Email</asp:ListItem>
    </asp:DropDownList>--%>
                        <%--<asp:SqlDataSource ID="GroupSource" runat="server" 
                     ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
                     ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>" 
                     SelectCommand="SELECT [GroupId], [GroupName] FROM [tblGroupNameMaster]">
                 </asp:SqlDataSource>--%>
                    </td>
                    <td align="center">
                        <b>
                            <input id="txtgroupname" type="text" /></b>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblgroupsname" runat="server" Text="" Font-Bold="true" style=" font-family:Book Antiqua;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 272px" align="center" style=" font-family:Book Antiqua;">
                        <b><span style="font-size: medium; text-align: center; font-family:Book Antiqua;">&nbsp;&nbsp;&nbsp; Email </span>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </b>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtemail" runat="server" Width="431px" Height="120px" TextMode="MultiLine"
                            class="form-control" Style="float: left;" ReadOnly="True"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="RequiredFieldValidator"
                            Style="float: left;" ControlToValidate="txtemail" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="width: 272px" align="center" style=" font-family:Book Antiqua;">
                        <b><span style="font-size: medium; text-align: center; font-family:Book Antiqua;">&nbsp;&nbsp;&nbsp; Subject</span></b>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtSubject" runat="server" Width="403px" Height="37px" class="form-control"
                            Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSubject"
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width: 272px" align="center">
                        <span style="font-size: medium; text-align: center; font-family:Book Antiqua;">&nbsp;&nbsp;&nbsp; <b>Body</b>&nbsp;&nbsp;</span>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtmessage" MaxLength="160" runat="server" Height="124px" Width="431px"
                            TextMode="MultiLine" class="form-control" Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage"
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large" Style="float: left;"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Height="36px" class="btn btn-primary btn-lg"
                            OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <input class="btn btn-primary btn-danger" value="Clear" type="button" onclick="btnClear_Click();" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
