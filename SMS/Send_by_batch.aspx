<%@ Page Title="" Language="C#" MasterPageFile="~/MasterF/SMS.master" AutoEventWireup="true" CodeFile="Send_by_batch.aspx.cs" Inherits="SMS_Send_by_batch" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <link href="../css/StyleSheet.css" rel="stylesheet" type="text/css">
</link>
    <link href="../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css">
</link>
    <link href="../App_Themes/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            // BindContact()
            BindAcadmicYear();
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#ddldivision').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    BindContact();
                    //ContactTotextbox();
                }
            });

//            $('#ddldivision').bind("change", function () {
//                debugger;
//                if ($(this).val() != "0") {
//                    ContactTotextbox();
//                }
//            });

            fngetbatchcode("1");

            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function () {
                //deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
        });
        // ---------- Acadmic Year -----------------------------------

        function BindAcadmicYear() {
            $.ajax({
                type: "POST",
                url: "Send_by_batch.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                $('#ddlyear').get(0).options[0] = new Option("Select", "-1");
                                $.each(msg.d, function (index, item) {
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                                });
                                $('#ddlyear').bind("change", function () {
                                    //$('#txtbatchno')[0].value="";
                                    $('#txtstudent')[0].value = "";
                                    $('#autocompleteTable').hide();
                                    deleteRow('autocompleteTable');

                                    $('#ddlbatch').focus();
                                    
                                })

                                for (var i = 0; i < msg.d.length; i++) {
                                    if (msg.d[i].Isselected) {
                                        $('#ddlyear').val(msg.d[i].ID);

                                    }
                                }
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    document.body.style.cursor = "default";
                }
            });
        } 

// ---------- Section -----------------------------------
        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Send_by_batch.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            //  $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            //   $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            // $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

        // ---------- Standard -----------------------------------

        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Send_by_batch.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

        // ---------------- Division --------------------

        function fngetDivison(batch, standard) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "Send_by_batch.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }

        //-------------------- Get All Contact -------------------

        function BindContact() {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "Send_by_batch.aspx/BindContact",
                //data: "{}",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;

                        $('#txtContactNo')[0].value = msg.d[0].SelfMobile;


                        $('#hidden1')[0].value = msg.d[0].SelfMobile; 
                    }
                    else {
                        // alert("No Record Found");
                        jAlert('No Record Found', 'Information Message', function (r) {

                        });
                    }
                },
                error: function () {
                    alert("Error");
                    jAlert('Error', 'Information Message', function (r) {

                    });
                }
            });
        }
  

        function SendMessage() {
            debugger;
            try {
                debugger;
                var a = $('#hidden1')[0].value;
                //var array = a.id.split(",");
                //var rowCount = array.rows.length;
                var array = a.split(",");

                var rowCount = array.length;
                var phn = "";
                var phoneno = "";
                for (var i = 0; i < rowCount; i++) {
               

                    var phnid = array[i];

                    if (phnid != "") {
                       //  phoneno = $(phnid)[0].value;
                        if (phn == "")
                            phn = phnid;
                        else {
                            if (phoneno != "0")
                                phn = phn + "," + phnid;
                        }
                    }
                    else {
                        phn == "0";
                    }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Send_by_batch.aspx/addTOSessionMobile",
                        //data: "{data:'" + phn + "',studentcode:'" + studentcode + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        data: "{data:'" + phn + "', Message:'" + $('#txtmessage')[0].value + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "100")
                                jAlert('Message Send..', 'INFORMATION MESSAGE', function (r) {
                                    return;
                                });
                            else {
                                jAlert('Message Not Send..', 'ERROR MESSAGE', function (r) {
                                    return;
                                });
                            }
                            //fnGetPage();
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }
      

    </script>

    <input type="hidden" id="hiddentgroupid" enableviewstate="true" />
     <input type="hidden" id="hidden1" enableviewstate="true" />
    <div align="center">
        <div class="well">
            <table style="width: 100%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
                <tr>
                   <td class="Label" align="right">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
                </tr>
                <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                </tr>
                <tr>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                    <td style="width: 400px" align="left" class="Label">
                      CONTACT NUMBER 
                       
                    </td>
                    <td style="width: 484px">
                     <textarea id="txtContactNo" rows="4" cols="50" name="comment" form="usrform" disabled="disabled"></textarea>
                        <%--<asp:TextBox ID="txtContactNo" runat="server" Width="431px" Height="120px" TextMode="MultiLine"
                            class="form-control" Style="float: left;"></asp:TextBox>--%>
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="RequiredFieldValidator"
                            Style="float: left;" ControlToValidate="txtContactNo" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>--%>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
             <tr>
                    <td style="width: 400px" align="center" class="Label">
                       MESSAGE
                    </td>
                    <td style="width: 484px">
                       <%-- <asp:TextBox ID="txtmessage" MaxLength="160" runat="server" Height="124px" Width="431px"
                            TextMode="MultiLine" class="form-control" Style="float: left;"></asp:TextBox>--%>

                         <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage"
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large" Style="float: left;"></asp:RequiredFieldValidator>--%>
                       <textarea id="txtmessage" rows="4" cols="50" name="comment" form="usrform" placeholder="Enter Message here"></textarea>

                       
                        
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--<asp:Button ID="btnSubmit" runat="server" Text="Submit" Height="36px" class="btn btn-primary btn-lg"
                            OnClick="btnSubmit_Click" />--%>
                            <input type="button" id="btnSubmit" class="btn btn-primary btn-lg" value="Submit" onclick="SendMessage();" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       <%-- <asp:Button ID="btnClear" runat="server" Text="Clear" Height="35px" Width="67px"
                            class="btn-danger" OnClick="btnClear_Click" />--%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <input class="btn-btn-danger btn-lg" style="background:red; color: white;" id="btnclear" value="Clear" type="button" onclick="location.reload();" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                             <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
            </table>
        </div>
    </div>
    
</asp:Content>