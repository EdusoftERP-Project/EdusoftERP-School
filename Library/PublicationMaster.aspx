<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PublicationMaster.aspx.cs" Inherits="Library_PublicationMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            //$('#tableUpdation').hide();
            $('#table2').hide();
            $('#tableUpdation').show();
            DisplayVendorInformation();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";
            //<input type="hidden" value="Masters" class="pageHead" /> 

            $('#txtpublicationName').focus();

            $('#txtpublicationName').bind('keyup', function (e) {
                if ($('#txtpublicationName')[0].value != "") {
                    if ($('#txtpublicationName')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "2") {
                            fngetDepartment($('#txtpublicationName'));
                        }
                    }
                }
            });
            $('#txtpublicationName').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtpublicationName')[0].value != "") {
                            if ($('#txtpublicationName')[0].value.length < 3) {
                                fngetdataOnBatchCodeEnter();
                            }
                            else
                                fngetdatafordelete();
                        }
                    }
                }
            });
        });


        function OnRadioClick(ratio) 
        {
            debugger;
            if (ratio.value == "2") {
                $('#table2').hide();
                    $('#tableUpdation').show();
                    DisplayVendorInformation();
                    $('#rbtexisting').attr('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    $('#btnsubmit')[0].value = "Update";

                }
            else {
                $('#txtpublicationName')[0].value = "";
                $('#txtdescription')[0].value = "";
                    $('#table2').show();
                    $('#tableUpdation').hide();
                    $('#btnsubmit')[0].value = "Submit";
                    $('#rbtnew').attr('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);

                }
            
         
        }

        function DisplayVendorInformation() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PublicationMaster.aspx/DisplayVendorInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        //$("#tableUpdation").find("tbody").append("<tr  class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.BookPublicationID + "</td><td>" + obj.Publication_Name + "</td><td>" + obj.Description + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=UpdatePublication('" + obj.BookPublicationID + "')>Update</a></td></tr>");
                        $("#tableUpdation").find("tbody").append("<tr  class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Publication_Name + "</td><td>" + obj.Description + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=UpdatePublication('" + obj.BookPublicationID + "')>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none; color:red' onclick=PromptAlert('" + obj.BookPublicationID + "')>Delete</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }
        function UpdatePublication(BookPublicationID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    UpdatePublication1(BookPublicationID);
                }
            });
        }
        function UpdatePublication1(BookPublicationID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $('#table2').show();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            UpdatePublication2(BookPublicationID);
        }
        function UpdatePublication2(BookPublicationID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{BookPublicationID: '" + BookPublicationID + "'}",
                url: "PublicationMaster.aspx/EditVendor3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $('#btnsubmit').attr("disabled", null);
                    $('#table2').show();
                    $('#hiddenPublicationID').val(JSON.parse(msg.d)[0].BookPublicationID);
                    $("#txtpublicationName").val(JSON.parse(msg.d)[0].Publication_Name);
                    $("#txtdescription").val(JSON.parse(msg.d)[0].Description);

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function fngetDepartment(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetPublication",
                data: "{Publication:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#hiddenPublicationID')[0].value = LTrim(RTrim(loc_array[2]));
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

        function fninsertPublication() {
            
            debugger;
            if ($('input[name=radiobutton]:checked').val()=="2")
            { $('#table2').show(); }
            $('#table2').show();
            if ($('#txtpublicationName')[0].value == "") {
                jAlert('Please enter Name', 'Warning Message', function (r) {
                    $('#txtpublicationName').focus();
                });
                return;
            }

            var ListDetails = [
              
               $('#txtpublicationName')[0].value,
               $('#txtdescription')[0].value,
               $('#hiddenPublicationID')[0].value,
               $('input[name=radiobutton]:checked').val()
              
              ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "PublicationMaster.aspx/InsertupdatePublicationDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#btnsubmit').prop('disabled', 'disabled');
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert(' already exists.', 'Information Message', function (r) {
                                        window.location.href = "PublicationMaster.aspx";
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtpublicationName').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Publication inserted.', 'Information Message', function (r) {
                                        window.location.href = "PublicationMaster.aspx";
                                    });
                                    break;
                                case "50":
                                    jAlert('Publication updated.', 'Information Message', function (r) {
                                        window.location.href = "PublicationMaster.aspx";
                                    });
                                    break;
                                default:
                                    jAlert('Publication not updated.', 'Information Message', function (r) {
                                        window.location.href = "PublicationMaster.aspx";
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting publication details', 'Error Message', function (r) {
                                //ClearForm();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                    return;
                }
            });
        }

        function fnGetExistingDetails() {
            debugger;
            if ($('#txtpublicationName')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtpublicationName').focus();
                });
                return;
            }

            var loc_array = $('#txtpublicationName')[0].value.split('|');
            $('#txtpublicationName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "PublicationMaster.aspx/GetExistingPublicationDetails",
                data: "{PublicationName:'" + $('#txtpublicationName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtpublicationName').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;

            $('#hiddenPublicationID')[0].value = item.ID;
            $('#txtpublicationName')[0].value = item.BatchCode;
            $('#txtdescription')[0].value = item.BatchFor;
            $('#txtpublicationName').focus();
        }

        //on batchcode enter
        function fngetdatafordelete() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtpublicationName')[0].value.split('|');
            $('#txtpublicationName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "PublicationMaster.aspx/GetExistingPublicationDetails",
                data: "{PublicationName:'" + $('#txtpublicationName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtpublicationName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtpublicationName').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtpublicationName')[0].value.split('|');
            $('#txtpublicationName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "PublicationMaster.aspx/GetExistingPublicationOnEnter",
                data: "{PublicationName:'" + $('#txtpublicationName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtpublicationName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtpublicationName').focus();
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BatchFor;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='center' >";

                                tds += "<a href='' style='text-decoration: none; onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"
                                tds += "</td>";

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

        function PromptAlert(PublicationID) {
            jConfirm('Are u sure, wants to delete this publication', 'Alert', function (r) {
                if (r) {
                    fndeletepublication(PublicationID);
                }
            });
        }
        function fndeletepublication(PublicationID) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "PublicationMaster.aspx/DeletePublication",
                   data: "{PublicationID:'" + PublicationID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Publication deleted successfully', 'Record deleted', function (r) {
                                   window.location.href = "PublicationMaster.aspx";
                                   if ($('#txtpublicationName')[0].value != "") {
                                       if ($('#txtpublicationName')[0].value.length < 3) {
                                           fngetdataOnBatchCodeEnter();
                                       }
                                       else
                                           fngetdatafordelete();
                                   }
                               });
                               break;
                           case "50":
                               jAlert('Publication not deleted,Publication not exists.', 'Record not deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Publication not deleted.', 'Record not deleted', function (r) { window.location.href = "PublicationMaster.aspx"; });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }            
    </script>


    
    <div class="RightColumn">
    <input type="hidden" value="Library" class="pageHead" /> 
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Publication Master </span>--%>
        <input type="hidden" id="hiddenPublicationID" enableviewstate="true" />
        
        <div class="header" style="color:White; font-family: Book Antiqua; padding-left:0px;">
        <center><table  id="table1" >
            <tr>
                <td colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;
                    <input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" style="display:none;" checked="checked" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE&nbsp;--%>
                <%--    <input type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                                onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION&nbsp;--%>
                </td>
            </tr>
            </table></center>
        </div>

  <table class="data-table" id="table2" style="font-family:Book Antiqua">
            <tr>
                <td  align="right" style="width: 40%;">
                    Publication Name&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtpublicationName" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm"  style="width:45%"/>
                </td>
            </tr>
            <tr id="trdescription">
                <td  align="right" style="width: 40%;">
                    Description<%--&nbsp;&nbsp;<span style="color:red">*</span>--%>
                </td>
                <td align="left">
                    <input type="text" id="txtdescription" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:45%" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsertPublication();"/>
                    <input type="button" id="btnclear" class="btn btn-info" value="Clear" onclick="window.location='../Library/PublicationMaster.aspx'"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
         <table style="width: 70%; font-family:Book Antiqua" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
             <tr style="color:Blue;">
                <td>
                    Sr.No
                </td>
               <%-- <td>
                    Publication Id
                </td>--%>
                <td>
                    Publication Name
                </td>
                <td>
                    Description
                </td>
                <td>
                    Update
                </td>
                 <td>
                    Delete
                </td>
             
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
             <tr style="color:Blue;">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Publication Name
                </td>
                <td style="width: 20%;">
                    Description
                </td>
                <td style="width: 5%;">
                DELETE
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

