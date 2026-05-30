<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PendingAdditionalFee.aspx.cs" Inherits="Reports_PendingAdditionalFee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
      a
      {
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
</style>
    <script type="text/javascript" language="javascipt">
        $(document).ready(function () {
            $('#txtbatchno').focus();
            //            GetMenusDetails();
        });


        function OnRadioClick(ratio) {
            debugger;
            //$('#ddlclass')[0].value = "0";
            $('#table1 input:text').each(function (index) {
                //$('#txtbatchfor')[0].innerHTML = "";
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#btnsubmit').prop('disabled', null);
            $('#txtbatchno').focus();
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            deleteRow('autocompleteTable');
            //            
            if (ratio.value == "2") {
                $("#table1").hide();
                $("#autocompleteTable").show();
                $('#txtbatchno').focus();
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                fnGetExistingDetails("0");
            }
            else {
                $('#ddlclass').children('option').remove();
                $("#table1").show();
                $("#autocompleteTable").hide();
                $('#txtbatchno').prop('disabled', null);
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtbatchno').focus();
            }
        }
        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 32 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "32")
                                pre = 1;
                            if (parseInt(ad) == "33")
                                pri = 1;
                            if (parseInt(ad) == "34")
                                sec = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 32; k < 35; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];

                        if (data == "BatchCodeMaster.aspx" && parseInt(pre) == "1")
                            return false;
                        else if (data == "BatchMaster.aspx" && parseInt(pri) == "1")
                            return false;
                        else if (data == "frmclassmaster.aspx" && parseInt(sec) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Master/BatchCodeMaster.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Master/BatchMaster.aspx";
                        else if (parseInt(pre) != "1" && parseInt(sec) == "1")
                            window.parent.location = "../Master/frmclassmaster.aspx";
                    }
                    else {
                        for (var k = 32; k < 35; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function fngetClassCodeOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetClassCodeOnKeyEnter",
                    data: "{ClassCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#hiddenClassID')[0].value = LTrim(RTrim(loc_array[4]));
                                $('#txtromankey')[0].value = LTrim(RTrim(loc_array[6]));
                                $('#txtclassnumber')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));


                                return false;
                            }
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fnkeypress(control) {
            if (event.keyCode == 13) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtbatchno')[0].value == "") {
                        jAlert('Please enter Section', 'Information Message', 'theme:error', function (r) {
                            control.focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingDetails("0");
                    }
                }
                else {
                    keypress(control);
                }
            }
        }
        function fninsertBatch() {
            if ($('#txtbatchno')[0].value == "") {
                jAlert('Please enter Section ', 'Information Message', function (r) {
                    $('#txtbatchno').focus();
                });
                return;
            }

            var ListDetails =
             [$('#txtbatchno')[0].value,
             $('input[name=radiobutton]:checked').val(),
             $('#hiddenBatchID')[0].value,
             batchcode];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "BatchcodeMaster.aspx/InsertupdateBatchDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Section already exists.', 'Information Message', function (r) {
                                        //$('#hiddenBatchID')[0].value="";
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtbatchno').focus();
                                        $('#txtbatchno')[0].value = "";
                                    });
                                    break;
                                case "100":

                                    jAlert('Section inserted.', 'Information Message', function (r) {
                                    });

                                    break;
                                case "456":
                                    jAlert('&nbsp;&nbsp;&nbsp;Section cannot be updated.\n&nbsp;&nbsp;&nbsp;Admission had taken in this Section', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "50":
                                    jAlert('Section updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Section not updated.', 'Information Message', function (r) {

                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Section details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }



        function fnGetExistingDetails(CLASS_ID) {

            $.ajax({
                type: "POST",
                url: "BatchCodeMaster.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (CLASS_ID == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            //                            AssignvalueTextBoxes(msg.d[0]);
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtorgid').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                }
            });

        }
        var batchcode = "";
        function AssignvalueTextBoxes(item) {
            // $('#hiddenBatchID')[0].value=item.BatchID;
            $('#hiddenBatchID')[0].value = item.BatchID;
            $('#txtbatchno')[0].value = item.BatchCode;
            batchcode = item.BatchCode;
        }

        //on batchcode enter
        function fngetdatafordelete() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
                data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtclass').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlclass').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter(control) {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $(control)[0].value.split('|');
            $(control)[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
                data: "{BatchCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $(control).focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $(control).focus();
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<a href='#' onclick='Update(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
                                break;

                            case 3:
                                //                                tds += "<td style='width:10%;' align='center'>";
                                //                                var username = '<%= Session["UserName"] %>';
                                //                                var Access = '<%= Session["Access"] %>';
                                //                                if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin")
                                //                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].BatchFor | msg.d[z].Division + ")' class='table-delete'></a>"
                                //                                else
                                //                                    tds += "<a href='#' class='table-delete'></a>"
                                //                                tds += "</td>";
                                break;
                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }


        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function PromptAlert(strClassID) {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeleteClass(strClassID);
                }
            });
        }
        function Update(CLASS_ID) {
            $.ajax({
                type: "POST",
                url: "BatchCodeMaster.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        //                        fnGetExistingDetails(DanceType);
                        AssignvalueTextBoxes(msg.d[0]);

                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            //                            $ ('#txtdancetype').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchcode').focus(); });
                }
            });
        }

        
        
        
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
   
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master Creation >>Pending Additional Fee </span>

        <div class="header" style="padding-left: 1%; background-color: #060613; color: FloralWhite;">

         <div class="header" style="padding-left:0%;background-color:#060613">
                <table align="center" style="font-size: 16px;">
            <tr>
                <td id="g32" <%--style="display:none;"--%>>
                <a href="PendingFeeReport.aspx" > <input type="radio" value="1" id="rbtmonth" class="inputRadio"
                    name="menu" onclick="window.open('PendingFeeReport.aspx','_self');" />&nbsp;&nbsp;Pending Fee    &nbsp;&nbsp;</a>&nbsp;&nbsp;
                </td>
                <td id="g33" <%--style="display:none;"--%>>
                <a href="OtherPendingFeeReport.aspx"><input type="radio"  value="2"  id="rbtcomputer" class="inputRadio" 
                   name="menu" onclick="window.open('OtherPendingFeeReport.aspx','_self');" />&nbsp;&nbsp;Other Pending Fee</a>&nbsp;&nbsp;
               </td>
               <td id="g34" <%--style="display:none;"--%>>
                <a href="PendingAdditionalFee.aspx"><input type="radio" value="3"  checked="checked" id="Radio1" class="inputRadio" 
                   name="menu" onclick="window.open('PendingAdditionalFee.aspx','_self');" />&nbsp;&nbsp;Pending Additional Fee</a>&nbsp;&nbsp;
                </td>
           </tr>
           </table>
            </div>
      
    </div>


        
    
    <div class="form">
        <table class="data-table" id="table1">
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Section
                </td>
                <td style="width: 236px">
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtbatch" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Standard
                </td>
                <td style="width: 236px">
                    <select id="ddlclass" style="width: 133px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtclass" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Division
                </td>
                <td style="width: 236px">
                    <select id="ddldivision" style="width: 133px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtdivision" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Student Code
                </td>
                <td style="width: 236px">
                    <input id="txtapplicant"  onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 133px" />
                </td>
                <td id="txtname" align="left" colspan="2">
                </td>
            </tr>
            <%--<tr id="trfee" style="display:none;">
                <td align="right" class="Label" style="width: 389px">
                    Fee Type
                </td>
                <td style="width: 236px">
                    <select class="form-control input-sm" id="ddlfeetype" style="width: 133px;">
                        <option value="0">SELECT</option>
                        <option value="20">ALL FEES</option>
                        <option value="9">TUITION</option>
                        <option value="3">COMPUTER</option>
                        <option value="4">TERM-II</option>
                        <option value="12">INSTALLMENT</option>
                        <option value="11">BUS</option>
                        <option value="10">DANCE</option>
                        <option value="13">EXAM</option>
                    </select>
                </td>
            </tr>--%>
            
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />
                    <input type="button" value="Clear" class="button btn-danger" id="btnclear" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="overflow: auto">
            <table id="autocompleteTable" class="data-table" style="width: 100%;">
                <tr>
                    <td style="width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 19%;">
                        <b>Name</b>
                    </td>
                    <td style="width: 5%;">
                        <b>RN</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Std</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Tuition</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Computer</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Term II</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Installment</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Exam</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Bus</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Dance</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Total 
                            Pending</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
