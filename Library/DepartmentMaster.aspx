<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DepartmentMaster.aspx.cs" Inherits="Library_DepartmentMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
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
            $("#tableUpdation").hide();
            //$('#txtdepartmentName').focus();
            $("#tableUpdation").show();
            $('#table2').hide();
            $("#trdepart").hide();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);

            $("#trdepart").hide();
            $('#btnsubmit')[0].value = "Update";
            DisplayVendorInformation();            
            if ($('#txtdepartmentName')[0].value != "") {
                if ($('#txtdepartmentName')[0].value.length > 1) {
                    fngetDepartment($('#txtbatchno'));
                    $("#table2").show();
                }
            }
            $('#txtdepartmentName').bind('keyup', function (e) {
                if ($('#txtdepartmentName')[0].value != "") {
                    if ($('#txtdepartmentName')[0].value.length >= 1) {
                        fngetDepartment($('#txtdepartmentName'));
                    }
                }
            });
            $('#txtdepartmentName').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtdepartmentName')[0].value != "") {
                            if ($('#txtdepartmentName')[0].value.length < 3) {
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
            $('#hiddenDepartmentID')[0].value = "";
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#btnsubmit').prop('disabled', null);

            if (ratio.value == "3") {
                $('#autocompleteTable').show();
                deleteRow('autocompleteTable');
                $('#trdescription').hide();
//                $('#trbutton').hide();
            }
            else {

                $('#autocompleteTable').hide();
                $('#trdescription').hide();
               
                if (ratio.value == "2") {
                    $("#tableUpdation").show();
                    $('#table2').hide();
                    $("#trdepart").hide();
//                    $('#trbutton').hide();
                    DisplayVendorInformation();

                    if ($('#txtdepartmentName')[0].value != "") {
                    if ($('#txtdepartmentName')[0].value.length > 1) {
                            fngetDepartment($('#txtbatchno'));
                            $("#table2").show();
                        }
                    }
                }

                else if (ratio.value == "1") {
                    $('#table2').show();
                    $("#trdepart").show();
                    $("#trdescription").show();
                    $("#trbutton").show();
                    $('#txtdepartmentName')[0].value="";
                    $('#txtdescription')[0].value = "";
                    $("#tableUpdation").hide();
                }

//                $('#trdescription').show();
                $('#trbutton').show();
                if (ratio.value == "2") {
                    $('#table2').hide();
                    $('#rbtexisting').attr('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    
                    $("#trdepart").hide();
                    $('#btnsubmit')[0].value = "Update";
                }
                else {
                    $('#table2').show();
                    $('#txtdepartmentName')[0].value = "";
                    $('#txtdescription')[0].value = "";
                    $('#btnsubmit')[0].value = "Submit";
                    $('#rbtnew').attr('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);

                }
            }
//            $('#txtdepartmentName').focus();
        }
        function fngetDepartment(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetDepartment",
                data: "{Department:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#hiddenDepartmentID')[0].value = LTrim(RTrim(loc_array[2]));
                           $('#txtdepartmentName')[0].value= LTrim(RTrim(loc_array[0]));
                           $('#txtdescription')[0].value= LTrim(RTrim(loc_array[1]));
                           $('#hiddenDepartmentID')[0].value = LTrim(RTrim(loc_array[2]));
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

        function fninsertDepartment() {

            debugger;
            if ($('#txtdepartmentName')[0].value == "") {
                jAlert('Please enter Supplier Name', 'Warning Message', function (r) {
                    $('#txtdepartmentName').focus();
                });
                return;
            }

            var ListDetails = [
               $('#txtdepartmentName')[0].value,
               $('#txtdescription')[0].value,
               $('#hiddenDepartmentID')[0].value,
               $('input[name=radiobutton]:checked').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "DepartmentMaster.aspx/InsertupdateDepartmentDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Supplier already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtdepartmentName').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Supplier inserted.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Supplier updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Supplier not updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Supplier details', 'Error Message', function (r) {
                                window.location.reload();
                                //ClearForm();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            window.location.reload();
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        window.location.reload();
                        //ClearForm();
                    });
                    return;
                    return;
                }
            });
        }

        function fnGetExistingDetails() {
            if ($('#txtdepartmentName')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtdepartmentName').focus();
                });
                return;
            }

            var loc_array = $('#txtdepartmentName')[0].value.split('|');
            $('#txtdepartmentName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetExistingDepartmentDetails",
                data: "{DepartmentName:'" + $('#txtdepartmentName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtdepartmentName').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {

            $('#hiddenDepartmentID')[0].value = item.ID;
            $('#txtdepartmentName')[0].value = item.BatchCode;
            $('#txtdescription')[0].value = item.BatchFor;
            $('#txtdepartmentName').focus();
        }

        //on batchcode enter
        function fngetdatafordelete() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtdepartmentName')[0].value.split('|');
            $('#txtdepartmentName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetExistingDepartmentDetails",
                data: "{DepartmentName:'" + $('#txtdepartmentName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtdepartmentName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtdepartmentName').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtdepartmentName')[0].value.split('|');
            $('#txtdepartmentName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "DepartmentMaster.aspx/GetExistingCategoryOnEnter",
                data: "{DepartmentName:'" + $('#txtdepartmentName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtdepartmentName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtdepartmentName').focus();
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
        
        //function PromptAlert(DepartmentID) {
        //    jConfirm('Are u sure, wants to delete this Department', 'Prompt for deletion', function (r) {
        //        if (r) {
        //            fndeletecategory(DepartmentID);
        //        }
        //    });
        //}
        function PromptAlert(Department_Name) {
            jConfirm('Are u sure, wants to delete this Supplier', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletecategory(Department_Name);
                }
            });
        }
        function fndeletecategory(Department_Name) {
            $.ajax(
               {
                   type: "POST",
                   url: "DepartmentMaster.aspx/DeleteDepartment",
                   data: "{DepartmentID:'" + Department_Name + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Supplier deleted successfully', 'Record deleted', function (r) {
                                   window.location.href = "DepartmentMaster.aspx";
                                   if ($('#txtdepartmentName')[0].value != "") {
                                       if ($('#txtdepartmentName')[0].value.length < 3) {
                                           fngetdataOnBatchCodeEnter();
                                       }
                                       else
                                           fngetdatafordelete();
                                   }
                               });
                               break;
                           case "50":
                               jAlert('Supplier not deleted,Supplier not exists.', 'Record not deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Supplier not deleted.', 'Record not deleted', function (r) { window.location.href = "DepartmentMaster.aspx"; });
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
                url: "DepartmentMaster.aspx/DisplayDepartmentInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#trbutton').hide();
                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();                      
                        var deptName = obj.Department_Name.replace(/'/g, "\\'").replace(/"/g, '\\"');
                        $("#tableUpdation").find("tbody").append(
                            "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'>" +
                            "<td>" + (index + 1) + "</td>" +
                            "<td>" + obj.Department_Name + "</td>" +
                            "<td>" + obj.Description + "</td>" +
                            "<td><a href='javascript:void(0);' style='text-decoration: none;color: blue;' " +
                            "onclick='UpdatePublication(\"" + deptName + "\")'><b>Edit</b></a></td>" +
                            "<td><a href='javascript:void(0);' style='text-decoration: none;color: red;' " +
                            "onclick='PromptAlert(\"" + deptName + "\")'><b>Delete</b></a></td>" +
                            "</tr>"
                        );
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                    return;
                }
            });
        }

           function UpdatePublication1(Department_Name) {
               debugger;
               $("#trdepart").show();
               $("#trdescription").show();
               $("#trbutton").show();

               $("#tableUpdation").hide();
               UpdatePublication2(Department_Name);
           }

           function UpdatePublication(Department_Name) {
               debugger;
               jConfirm('Update?', 'Confirm Action', function (r) {
                   if (r) {
                       $('#table2').show();
                       UpdatePublication1(Department_Name);
                   }
               });
           }


           function UpdatePublication2(Department_Name) {
               debugger;
               $.ajax({
                   type: "POST",
                   data: "{DepartmentName: '" + Department_Name + "'}",
                   url: "DepartmentMaster.aspx/EditDepartment",
                   contentType: "application/json;charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       debugger;
                       //$("#table1").show();
                       //$('#btnsubmit').attr("disabled", null);
                       $('#txtdepartmentName').val(JSON.parse(msg.d)[0].Department_Name);
                       $("#txtdescription").val(JSON.parse(msg.d)[0].Description);
                       $('#hiddenDepartmentID').val(JSON.parse(msg.d)[0].BookDepartmentID);


                   },
                   error: function (msg) {
                       console.log(msg);
                   }
               });
           }
         
//        =================HTML======================          
    </script>


    
    <div class="RightColumn">
    <input type="hidden" value="Library" class="pageHead" /> 
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Supplier Master </span>--%>
        <input type="hidden" id="hiddenDepartmentID" enableviewstate="true" />
       
       <div class="header" style="color:White; font-family: Book Antiqua;padding-left:0px; ">
       <center>
        <table id="table1">
            <tr>
                <td align="center"  colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;
                    <input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" checked="checked" style="display:none;" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE&nbsp;--%>
                <%--    <input type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                                onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION&nbsp;--%>
                </td>
            </tr>
            </table>
       </center>
       </div>

               <table class="data-table" id="table2" style="font-family:'Book Antiqua&gt;
            &lt;tr id='"trdepart">
                <td  align="right" style="width: 40%;">
                    Supplier Name&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtdepartmentName" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm"  style="width:33%"/>
                </td>
            </tr>
            <tr id="trdescription">
                <td  align="right" style="width: 40%;">
                    Description&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtdescription" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:250px;" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsertDepartment();"/>
                    <input type="button" id="btnclear" class="btn btn-info" value="Clear" onclick="location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none; font-family:Book Antiqua"">
             <tr style="color:Blue;">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Department Name
                </td>
                <td style="width: 20%;">
                    Description
                </td>
                <td style="width: 5%;">
                DELETE
                </td>
            </tr>
        </table>
         <table style="width: 90%; font-family:Book Antiqua;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                   <b>Sr.No</b>
                </td>
                <td>
                    <b>Supplier Name</b>
                </td>
                <td>
                   <b>Description</b>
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

