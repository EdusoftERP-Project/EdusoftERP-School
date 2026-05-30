<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="ExpenditureMaster.aspx.cs" Inherits="Account_ExpenditureMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#tableupdate").hide();
            FnGetSection();
            FnGetSection1();
            $("#txtpercentage").prop('disabled', 'disabled');
            $("#txttdsrate").prop('disabled', 'disabled');

            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $('#ddlAccountHolder').on('change', function () {
                // $('#tblshow').show();
                fnGetAccountHolderName("0");
            });


            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


            $("#txtpercentage").mask("99.99", { placeholder: '__.__' });

            $("#txttdsrate").mask("99.99", { placeholder: '__.__' });

            // $("#txtpercentage").prop('disabled', 'disabled');
            $('#txtexpenditurename').focus();
            $('#txtexpenditurecode').bind('keydown', function (e) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtexpenditurecode')[0].value != "") {

                        fnGetExistingExpenditureDetails();

                    }
                }
            });



            $('#Checkbox1').click(function () {
                if ($('#Checkbox1').is(":checked")) {

                    $("#txtpercentage").prop('disabled', false);
                }
                else {
                    $("#txtpercentage").prop('disabled', 'disabled');
                }
            });




            $('#Checkbox2').click(function () {
                if ($('#Checkbox2').is(":checked")) {

                    $("#txttdsrate").prop('disabled', false);
                }
                else {
                    $("#txttdsrate").prop('disabled', 'disabled');
                }
            });


        });


        function fninsertexpendituredetails() {
            debugger;

    var chk=0;
     if($('#chkisselected')[0].checked==true)
     {
        chk=1;
     }
     else
     {
        chk=0;
    }


    var GST = 0;
    if ($('#Checkbox1')[0].checked == true) {
        GST = 1;
    }
    else {
        GST = 0;
    }


    var TDS = 0;
    if ($('#Checkbox2')[0].checked == true) {
        TDS = 1;
    }
    else {
        TDS = 0;
    }

            if ($('#txtexpenditurename')[0].value == "") {
                jAlert('Please enter expenditure name', 'Warning Message', function(r) {
                    $('#txtexpenditurename').focus();
                });
                return;
            }


            if ($("#ddlsection")[0].value == "0") {
                jAlert("Please Select Section", "Information Message", function () {
                    $("#ddlsection").focus();
                });
                return false;
            }

            
            
            var ListDetails = [
            //$('#txtcompanyexpensecode')[0].value,
               $('#txtexpenditurename')[0].value,//0
               chk,//1
              $('#ddlexpense option:selected').text(),//2
               $('#txtAmount')[0].value,//3
               $('input[name=radiobutton]:checked').val(),//4
               $('#hiddenExpenditureCode')[0].value,//5
               GST, //6
                $('#txtpercentage')[0].value,//7
              TDS, //8
                $('#txttdsrate')[0].value, //9
                $('#ddlsection option:selected').val(),//10
                      $("#txtdate")[0].value,//11
                  $('#ddlsection option:selected').text()//12

               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "ExpenditureMaster.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                        location.reload();
                                    });
                                    break;
                                case "100":
                                    jAlert('Expenditure details inserted.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Expenditure details updated.', 'Information Message', function (r) {
                                        location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Expenditure details not updated.', 'Information Message', function (r) {
                                        location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                                location.reload();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
            $('#btnsubmit').prop('disabled', 'disabled');
        }
        function fngetExpenditureName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   $(control).autocomplete({ source: msg.d,
                    select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                              $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));                            
                            return false;
                        }
                     });
                },
                error: function(msg) {
                    jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                if (msg.d[z].Isselected == true)
//                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
//                                else
//                                    tds += "<td style='width:5%;' align='center'>";
//                                tds += msg.d[z].ID;
//                                tds += "</td>";
//                                break;
                            case 1:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:30%;' align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 2:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:30%;' align='left'>";
                                tds += msg.d[z].Name1;
                                tds += "</td>";
                                break;




                            case 3:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:10%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;

                            case 4:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:10%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].totalcardAmount.toFixed(2) + "%";
                                tds += "</td>";
                                break;



                            case 5:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:10%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].totalbounce.toFixed(2) + "%";
                                tds += "</td>";
                                break; 


                            case 6:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                // tds += "<a href='#' onclick='update_company(abc)' class='table-edit'></a>";
                                //tds += "<a href='#' onclick='Update(" + msg.d[z].CompanyExpense_Name + ")' class='table-edit'></a>"
                                tds += "</td>";
//                                tds += "<td style='width: 5%;text-align:center;padding-left: 23px;'>";
                                //tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'><b  style='background-color:rosybrown;color:black; display:none'>Delete</b>&emsp; <span  class='glyphicon glyphicon-delete'></span> </a>";
                                break;
//                            case 4:
//                                tds += "<td style='width:5%; 'align='center' >";
//                                var Access = '<%= Session["Access"] %>';
//                                tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
//                                // tds += "<a href='#' onclick='update_company(abc)' class='table-edit'></a>";
//                                //tds += "<a href='#' onclick='Update(" + msg.d[z].CompanyExpense_Name + ")' class='table-edit'></a>"
//                                tds += "</td>";
//                                break;
                            case 7:
                                if (msg.d[z].Isselected == true)
                                    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:15%;' align='center' >";
                                if (msg.d[z].ISBN == "1")
                                    tds += "<p style='color:red'>In-Active</p>"
                                else
                                    tds += "<p style='color:green'>Active</p>"
                                tds += "</td>";
                                break;

//                            case 7:     
//                                if (msg.d[z].Isselected == true)     
//                                    tds += "<td style='width:20%;font-weight:bold; color:Navy' align='center'>";     
//                                else     
//                                    tds += "<td style='width:20%; 'align='center' >";     
//                                tds += msg.d[z].CollgCode;     
//                                tds += "</td>";     
//                                break;     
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
        function fnGetExistingExpenditureDetails() {
            $('#autocompleteTable').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "ExpenditureMaster.aspx/GetExistingExpenditureDetailsforAddtable",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#table1').hide();

                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function(r) { $('#txtname').focus(); });
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { });
                }
            });
        }

        function Update(Expenditure_Code) {
            debugger;
            $.ajax({
                type: "POST",
                url: "ExpenditureMaster.aspx/GetExistingExpenditureDetails",
                data: "{Expenditure_Code:'" + Expenditure_Code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#tableupdate').hide();
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtname').focus();
                        });
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { $('#txtname').focus(); });
                }
            });
        }


           function fngetdataOnBatchCodeEnter() {
               $('#wait').show();
               $('#autocompleteTable').show();
               deleteRow('autocompleteTable');

               var loc_array = $('#txtbatchcode')[0].value.split('|');
               $('#txtbatchcode')[0].value = loc_array[0];
               $.ajax({
                   type: "POST",
                   url: "ExpenditureMaster.aspx/GetExistingBatchDetailsOnEnter",
                   data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       if (msg != "null" && msg != null) {
                           if (msg.d != "null" && msg.d != null) {
                               if (msg.d.length > 0) {
                                   addTableRow('#autocompleteTable', msg);
                                   $('#wait').hide();
                               } else {
                                   $('#wait').hide();
                                   jAlert('Record not found.', 'Information Message', function (r) {
                                       $('#txtbatchcode').focus();
                                   });
                               }
                           }
                       }
                   },
                   error: function (msg) {
                       $('#wait').hide();
                       alert(msg.d);
                       $('#autocompleteTable').hide();
                       $('#txtbatchcode').focus();
                   }
               });
           }

        function fngetdatafordelete() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtbatchcode')[0].value.split('|');
            $('#txtexpenditurecode')[0].value = loc_array[0];

            var data = "";
            if ($('input[name="radiobutton"]:checked').val() == "1") {
                data = loc_array[2];
            }

            if ($('input[name="radiobutton1"]:checked').val() == "2") {
                data = loc_array[2];
            }

            $.ajax({
                type: "POST",
                //url: "BatchMaster.aspx/GetExistingBatchDetails",
                //data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                url: "ExpenditureMaster.aspx/GetExistingBatchDetailsDelete",
                data: "{ExpCode:'" + $('#txtexpenditurecode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtexpenditurecode').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    //$('#autocompleteTable').hide();
                    //$('#txtbatchcode').focus();    
                }
            });
        }


        function AssignvalueTextBoxes(item) {
            debugger;
            $('#hiddenExpenditureCode')[0].value = item.ID;
            $('#txtdate')[0].value = item.AccountNo;
          //  $('#txtexpenditurecode')[0].value = item.ID;
            $('#txtexpenditurename')[0].value = item.Name;

          //  $('#ddlsection option:selected')[0].value = item.AccountType;

           // $("#ddlsection").empty();
           // $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
            $("#ddlsection").append("<option selected='--SELECT--' value=" + item.NoteBookName + ">" + item.AccountType + "</option>");



            //$("#ddlexpense").empty();
            $("#ddlexpense").append("<option selected='selected' value='YYY'>" + item.Name1 + "</option>");
            $('#txtAmount')[0].value = item.Amount.toFixed(2);
               $('#chkisselected')[0].value = item.ISBN;
               if (item.ISBN == 1) {
                   $('#chkisselected')[0].checked = true;
               }
               else {
                   $('#chkisselected')[0].checked = false;
               }

               if (item.FatherMail == 1) {
                   $('#Checkbox1')[0].checked = true;
               }
               else {
                   $('#Checkbox1')[0].checked = false;
               }

               if (item.Thursday == 1) {
                   $('#Checkbox2')[0].checked = true;
               }
               else {
                   $('#Checkbox2')[0].checked = false;
               }

               $('#txtpercentage')[0].value = item.totalcardAmount.toFixed(2);
               $('#txttdsrate')[0].value = item.totalbounce.toFixed(2);



              /* $('#ddlexpense').attr('disabled',true);*/
        }
        function OnRadioClick(ratio) {

//                if (ratio.value == "2") {
//                    //fngetBatchCode($('#txtbatchno'));
//                    if($('#txtexpenditurename')[0].value!=""){
//                        if($('#txtexpenditurename')[0].value.length > 1){
//                            //fngetExpenditure_NameOnKeyPress($('#txtexpenditurename'));
//                        }
//                    }
//                }
//                 $('#hiddenExpenditureCode')[0].value="";
//                 $('#btnsubmit').prop('disabled',null);
            $('#hiddenExpenditureCode')[0].value = "";
            $('#table1 input:text').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1 input:text').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1').show();
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);           
                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked','checked');
                    $('#rbtnew').prop('checked', null);
                    $('#table1').hide();
                    $('#tableupdate').show();
                    $('#autocompleteTable').hide();

                    $('#btnsubmit')[0].value = "UPDATE";
                  //  fnGetExistingExpenditureDetails("0");
                }
                else {
                    $('#tableupdate').hide();
                    $('#btnsubmit')[0].value = "SUBMIT";
 
                    $('#rbtnew').attr('checked','checked');
                    $('#rbtexisting').prop('checked', null);
                    window.location = 'ExpenditureMaster.aspx';
                    
                }
                 //$('#txtCompanyExpenseCode')[0].value="";
                $('#hiddenExpenditureCode')[0].value = "";
                $('#txtexpenditurecode')[0].value = "";
                 $('#txtexpenditurename')[0].value="";
                 $('#chkisselected')[0].value="";
                 $('#txtexpenditurename').focus();
                 $('#txtexpenditurecode')[0].value = "00";



             }


             function FnGetSection() {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{}",
                     url: "ExpenditureMaster.aspx/Getsection",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         $("#ddlsection").empty();
                       $("#ddlsection").append("<option value='0'>--SELECT--</option>");
                         $.each(JSON.parse(msg.d), function (index, obj) {
                             debugger;
                             $("#ddlsection").append("<option value='" + obj.AccountHolderName + "'>" + obj.PettyCashType + "</option>");
                         });
                     },
                     error: function (msg) {
                         jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                         });
                     }
                 });
             }


             function FnGetSection1() {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{}",
                     url: "ExpenditureMaster.aspx/Getsection",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         $("#ddlAccountHolder").empty();
                         $("#ddlAccountHolder").append("<option value='0'>--SELECT--</option>");
                         $.each(JSON.parse(msg.d), function (index, obj) {
                             debugger;
                             $("#ddlAccountHolder").append("<option value='" + obj.AccountHolderName + "'>" + obj.PettyCashType + "</option>");
                         });
                     },
                     error: function (msg) {
                         jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                         });
                     }
                 });
             }


             function fnGetAccountHolderName() {
                 debugger;
                 $('#autocompleteTable').show();
                 //deleteRow('autocompleteTable');
                 $.ajax({
                     type: "POST",
                     url: "ExpenditureMaster.aspx/GetExistingAccountHolder",
                     data: "{AccountHolderName: '" + $('#ddlAccountHolder option:selected').val() + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         deleteRow('autocompleteTable');
                         $('#autocompleteTable').hide();
                         if (msg.d.length > 0) {
                             // $('#div1').hide();
                             $('#autocompleteTable').show();
                             // assignmentvalue(msg.d[0]);
                             //deleteRow('autocompleteTable');
                             addTableRow('#autocompleteTable', msg);

                         }
                         else
                             jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                     },
                     error: function () {
                         jAlert('Loading Error', 'Error Message', function (r) { });
                     }
                 });
             }

             
        function deleteRow(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                //CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }




    
    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Create Expenditure Master </span>
    <div >

            <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle" style="background-color:darkcyan ; color: White;font-family: Book Antiqua;">
                 <input type="radio" value="3" id="Radio3" checked="checked" class="inputRadio3" name="radiobutton3"
                 onclick="window.location='../Account/ExpenditureMaster.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Expenditure Master</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio4" class="inputRadio4" name="radiobutton4"  onclick="window.location='../Account/IncomeMaster.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Income Master</span>
                </td>
            </tr>
        </table>
        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle" style="background-color:darkcyan ; color: White;font-family: Book Antiqua;">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                     onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">ADD</span>&nbsp&nbsp<input type="radio"
                     value="2" id="rbtexisting" class="inputRadio" name="radiobutton1" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">UPDATE</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="6" class="pagedivheader" align="center"  style="text-transform:capitalize;"> 
                    Expenditure Type Details
                </td>
            </tr>
            <tr>

            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Opening Date
            </td>
            <td colspan="5">
                <input type="text" placeholder="DD/MM/YYYY" class="form-control input-sm dateInput" style="width: 150px;" id="txtdate" />
            </td>
        </tr>

                <td  style="text-align:right; text-transform:capitalize;">
                     Expenditure Type&nbsp;&nbsp;
                </td>
                <td style="width: 17%;">
                    <input id="txtexpenditurename" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:100%; text-transform:capitalize;" />
                </td>

               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width: 10%;
                text-transform: capitalize; font-family: Book Antiqua;">
                List Of Expense
            </td>
            <td style="width: 10%;">
                <select class="form-control input-sm" id="ddlexpense" style="width: 150px; text-transform: capitalize;">
                    <option value="0">Select</option>
                    <option value="1">Capital Account</option>
                    <option value="2">Current Liabilities</option>
                    <option value="3">Direct Expenses</option>
                    <option value="4">Indirect Expenses</option>
                    <option value="5">Current Assets</option>
                    <option value="6">Deposits Assets</option>
                    <option value="7">Duties & Taxes</option>
                    <option value="8">Fixed Assets</option>
                    <option value="9">Investment</option>
                    <option value="10">Direct Income</option>
                    <option value="11">Indirect Income</option>
                </select>
            </td>
            <td colspan="2">
            </td>
            </tr>
            <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Opening Balance (Rs.)
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <input type="text" class="form-control input-sm" style="width:100%;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);"/>
            </td>

                 <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                text-transform: capitalize; font-family: Book Antiqua;">
                Account Holder
            </td>
            <td>
                <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform: capitalize;">
                    <option value="0">Select</option>
                </select>
            </td>

             </tr>

             <tr>

              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                          <span>GST%&nbsp;&nbsp;<span style="display: inline-block;">

               <input type="checkbox" id="Checkbox1" name="Checkbox1" value="1" />
               </span></span>
            </td>
                  <td>
                    <input id="txtpercentage" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:28%; text-transform:capitalize;" />
                </td>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                          <span>TDS Rate%&nbsp;&nbsp;<span style="display: inline-block;">

               <input type="checkbox" id="Checkbox2" name="Checkbox2" value="1" />
               </span></span>
            </td>
                  <td>
                    <input id="txttdsrate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width:28%; text-transform:capitalize;" />
                </td>
            </tr>
            <tr>
                <td  style="width:25%;  text-align:right; text-transform:capitalize;">
                    Is Cancel Expenditure &nbsp;&nbsp;
                </td>
                <td align="left" >
                    <input type="checkbox" id="chkisselected" name="cancelexpenditure" value="0" />
                </td >
                <td colspan="6">
                </td>
            </tr>
           <%-- </table>
            <table class="data-table">--%>
            <tr>
                <td align="center" colspan="6">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>


                <table  id='tableupdate' class="data-table" style=" width:60%;">
             <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Account Holder Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountHolder" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>

        </table>
        <br />
         <br />

        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
             <tr style="width: 70%; color:Blue;">
                <td style="width: 5%; text-transform:capitalize;" align="center">
                    Sr No
                </td>
                <%--<td style="width: 5%; text-transform:capitalize;" align="center">
                    Code
                </td>--%>
                <td style="width: 30%; text-transform:capitalize;" align="center">
                    Expenditure Name
                </td>

                 <td style="width: 10%; text-transform:capitalize;" align="center">
                  List Of Expense
                </td>



                  <td style="width: 10%; text-transform:capitalize;" align="center">
                    Opening Balance 
                </td>

                <td style="width: 10%; text-transform:capitalize;" align="center">
                  GST
                </td>
                <td style="width: 10%; text-transform:capitalize;" align="center">
                  TDS Rate
                </td>


                <td style="width: 10%; text-transform:capitalize;" align="center">
                    Update
                </td>
             
                <td style="width: 10%; text-transform:capitalize;" align="center">
                    Status
                </td>
            </tr>
        </table>
     </div>
</asp:Content>

