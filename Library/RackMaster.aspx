<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RackMaster.aspx.cs" Inherits="Library_RackMaster" %>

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

            //<input type="hidden" value="Masters" class="pageHead" /> 
            /*$("#tableUpdation").hide();*/
            //moti add
            $("#tableUpdation").show();
            $("#rackrow").hide();
            $("#trdescription").hide();

            DisplayVendorInformation();
            if ($('#txtrackName')[0].value != "") {
                if ($('#txtrackName')[0].value.length > 1) {
                    fngetRack($('#txtbatchno'));
                    $("#table2").show();

                }
            }
            //moti end
            $('#txtrackName').focus();

            $('#txtrackName').bind('keyup', function (e) {
                if ($('#txtrackName')[0].value != "") {
                    if ($('#txtrackName')[0].value.length >= 1) {
                        fngetRack($('#txtrackName'));
                    }
                }
            });
            $('#txtrackName').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtrackName')[0].value != "") {
                            if ($('#txtrackName')[0].value.length < 3) {
                                fngetdataOnBatchCodeEnter();
                            }
                            else
                                fngetdatafordelete();
                        }
                    }
                }
            });
        });


        function OnRadioClick(ratio) {
            debugger;
            $("#tableUpdation").show();
            $('#hiddenRackID')[0].value = "";
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "3") {
                $('#autocompleteTable').show();
                deleteRow('autocompleteTable');
                $('#trdescription').hide();
                //$('#trbutton').hide();
               
                
            }
            else {

                $('#autocompleteTable').hide();
                if (ratio.value == "2") {
                    $("#tableUpdation").show();


                    $("#rackrow").hide();
                    $("#trdescription").hide();
                          
                    DisplayVendorInformation();
                    if ($('#txtrackName')[0].value != "") {
                        if ($('#txtrackName')[0].value.length > 1) {
                            fngetRack($('#txtbatchno'));
                            $("#table2").show();
                          
                        }
                    }
                }
                else if (ratio.value == "1") {
                    $("#rackrow").show();
//                    $("#trdescription").hide();
                    $("#trdescription").show();
                    $("#trbutton").show();

                    $("#tableUpdation").hide();
                }
                
                $('#trbutton').show();
                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked', 'checked');

                    $('#rbtnew').prop('checked', null);

                    $('#btnsubmit')[0].value = "Update";
                }
                else {
                    $('#btnsubmit')[0].value = "Submit";
                    $('#rbtnew').attr('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);

                }
            }
            
        }
        function fngetRack(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "RackMaster.aspx/GetRack",
                data: "{Rack:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtrackName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtdescription')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#hiddenRackID')[0].value = LTrim(RTrim(loc_array[2]));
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

        function fninsertRack() {
            debugger;
            if ($('#txtrackName')[0].value == "") {
                jAlert('Please enter Rack No/Name', 'Warning Message', function (r) {
                    $('#txtrackName').focus();
                });
                return;
            }

            var ListDetails = [
               $('#txtrackName')[0].value,
               $('#txtdescription')[0].value,
               $('#hiddenRackID')[0].value,
               $('input[name=radiobutton]:checked').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "RackMaster.aspx/InsertupdateRackDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Rack already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtrackName').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Rack inserted.', 'Information Message', function (r) {
                                        window.location.href = "RackMaster.aspx";
                                    });
                                    break;
                                case "50":
                                    jAlert('Rack updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Rack not updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting category details', 'Error Message', function (r) {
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
            if ($('#txtrackName')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtrackName').focus();
                });
                return;

           
 }

            var loc_array = $('#txtrackName')[0].value.split('|');
            $('#txtrackName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "RackMaster.aspx/GetExistingCategoryDetails",
                data: "{RackName:'" + $('#txtrackName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtrackName').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;

            $('#hiddenRackID')[0].value = item.ID;
            $('#txtrackName')[0].value = item.BatchCode;
            $('#txtdescription')[0].value = item.BatchFor;
            $('#txtrackName').focus();
        }

        //on batchcode enter
        function fngetdatafordelete() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtrackName')[0].value.split('|');
            $('#txtrackName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "RackMaster.aspx/GetExistingCategoryDetails",
                data: "{RackName:'" + $('#txtrackName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtrackName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtrackName').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtrackName')[0].value.split('|');
            $('#txtrackName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "RackMaster.aspx/GetExistingCategoryOnEnter",
                data: "{RackName:'" + $('#txtrackName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtrackName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtrackName').focus();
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

        function PromptAlert(BookRackID) {
            jConfirm('Are u sure, wants to delete this category', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeleteRack(BookRackID);
                }
            });
        }
        function fndeleteRack(BookRackID) {
            $.ajax(
               {
                   type: "POST",
                   url: "RackMaster.aspx/DeleteRack",
                   data: "{RackID:'" + BookRackID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Rack deleted successfully', 'Record deleted', function (r) {
                                   window.location.href = "RackMaster.aspx";
                                   if ($('#txtrackName')[0].value != "") {
                                       if ($('#txtrackName')[0].value.length < 3) {
                                           fngetdataOnBatchCodeEnter();
                                           
                                       }
                                       else
                                           fngetdatafordelete();
                                       window.location.href = "RackMaster.aspx";
                                   }
                               });
                               break;
                           case "50":
                               jAlert('Rack not deleted,Category not exists.', 'Record not deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Rack not deleted.', 'Record not deleted', function (r) { });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
           }

           //        Autotable for Updation  

           function DisplayVendorInformation() {
               debugger;
               $.ajax({
                   type: "POST",
                   data: "{}",
                   url: "RackMaster.aspx/DisplayRackInformation",
                   contentType: "application/json;charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       $('#trbutton').hide();
                       $("#tableUpdation").find("tbody").empty();
                       var data = JSON.parse(msg.d);
                       $.each(data, function (index, obj) {
                           $("#tableUpdation").show();
                           $("#tableUpdation").find("tbody").append("<tr  class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Rack_Name + "</td><td>" + obj.Maximum_Books + "</td><td><a href='javascript:void(0);' style='text-decoration: none;color:  blue;' onclick=UpdatePublication('" + obj.Rack_Name + "')><b>Edit</b></a></td><td><a href='javascript:void(0);' style='text-decoration: none;color:  red;' onclick=PromptAlert('" + obj.BookRackID + "')><b>Delete</b></a></td></tr>");
                       });
                   },
                   error: function (msg) {
                       jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                       });
                       return;

                   }
               });
           }
           function UpdatePublication1(Rack_Name) {
               debugger;
               $("#rackrow").show();
               $("#trdescription").show();
               $("#trbutton").show();
               $("#tableUpdation").hide();
                UpdatePublication2(Rack_Name);
           }

           function UpdatePublication(Rack_Name) {
            debugger;
            jConfirm('edit?', 'Confirm Action', function (r) {
                if (r) {
                    UpdatePublication1(Rack_Name);
                }
            });
        }
        

           function UpdatePublication2(Rack_Name) {
               debugger;
               $.ajax({
                   type: "POST",
                   data: "{RackName: '" + Rack_Name + "'}",
                   url: "RackMaster.aspx/EditRack",
                   contentType: "application/json;charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       debugger;
                      
                       $('#txtrackName').val(JSON.parse(msg.d)[0].Rack_Name);
                       $("#txtdescription").val(JSON.parse(msg.d)[0].Maximum_Books);
                       $('#hiddenRackID').val(JSON.parse(msg.d)[0].BookRackID);

                   },
                   error: function (msg) {
                       console.log(msg);
                   }
               });
           }
         
         
    </script>


    
    <div class="RightColumn">
    <input type="hidden" value="Library" class="pageHead" /> 
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Rack Master </span>--%>
        <input type="hidden" id="hiddenRackID" enableviewstate="true" />
        
        <div class="header" style="color: White;font-family: Book Antiqua;padding-left:0px;">
        <center>
        <table id="table1" >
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
            </table>
        </center>
        </div>
        

                    <table class="data-table" id="table2" style=" font-family: Book Antiqua; ">
            <tr id='rackrow'>
                <td  align="right" id="RAck" style="width: 40%;">
                    Rack No/Name&nbsp;&nbsp;<span style="color:red;">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtrackName" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm"  style="width:33%"/>
                </td>
            </tr>
            <tr id="trdescription">
                <td  align="right" id="max" style="width: 40%;">
                    Maximum Books&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtdescription" onkeydown="fnNumericvalidation(this);" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:250px;" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsertRack();"/>
                    <input type="button" id="btnclear" class="btn btn-info" value="Clear" onclick="window.location='../Library/RackMaster.aspx'"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%;font-family: Book Antiqua; display: none; font-family: Book Antiqua; ">
            <tr>
                <td style="width: 5%; color:Blue;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Rack Name
                </td>
                <td style="width: 20%;">
                    Description
                </td>
                <td style="width: 5%;">
                DELETE
                </td>
            </tr>
        </table>
        <table class="data-table" id="table3">
        </table>

<%--        Rack Update Autotable--%>

  <table style="width: 70%;font-family: Book Antiqua;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                   <b>Sr.No</b>
                </td>
                <td>
                    <b>Rack No/Name</b>
                </td>
                <td>
                   <b> Maximum Book</b>
                </td>
                 <td>
                   <b> Update</b>
                </td>
              <td>
                   <b> Delete</b>
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    </div>

</asp:Content>

