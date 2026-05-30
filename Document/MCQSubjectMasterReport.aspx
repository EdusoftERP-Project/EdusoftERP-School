<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MCQSubjectMasterReport.aspx.cs" Inherits="Master_AadharCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">


    $(document).ready(function () {

        fngetbatchcode("3");
        $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        $('#ddlbatch').bind('change', function () {
            fngetStandard($('#ddlbatch option:selected').text());
        });

        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                //fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });
        $('#ddlbatch').focus();
    });

    function getdetails() {
        debugger;
        $.ajax({
            type: "POST",
            url: "StudentAddress.aspx/getstudent",
            data: "{batch: '" + $('#ddlbatch option:selected').text() + "', standard: '" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value+ "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow('autocompleteTable');
                    addTableRowDetails('#autocompleteTable', msg);
                    $('#Button1').prop('disabled', 'disabled');
                }

            },
            error: function () {
            }
        });
    }


    function fnkeydown(control) {
        debugger;
        $(control).bind('keydown', function (e){
            var key = e.which;

            if (key == 13) {
                var splitValue = control.id.split('_');
                if (control.value != "") {
                    fninsertdate();
                }
            }
        });
    }        



    function fnGetStudentRef() {
        debugger;
        //alert('crap');
        $.ajax({
            type: "POST",
            url: "AllFeeEntry.aspx/GetStudentCodeFromRef",
            data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "-10") {
                    jAlert('Record Not Found', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    var studentcode = msg.d;
                    $('#txtapplicant')[0].value = studentcode;
                    fngetdataOnStudentCodeEnter();
                }
            },
            error: function (msg) {
            }
        });

    }


    function addTableRowDetails(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        //            var Access = '<%= Session["Access"] %>';
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i <= n; i++) {
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += msg.d[z].Status;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:07%;' align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%;' align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;


                        case 5:
                            tds += "<td style='width:40%;' align='center' >";
                            //							
                            tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);'  style='width:718px;height: 37px; font-size: smaller;font-weight: 700;text-transform: uppercase;'   value='" + msg.d[z].Date + " '/></td>";
                            $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

                            break;

                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            debugger;
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
    }

    function trimTextBox(cnnntr) {
    }

   

		function Edit(control) {
		    debugger;
		    var string = control.id.split('_');
		    $("#Autotable").hide();
		    $("#table2").show();
		    $("#hiddenID")[0].value = string[0];
		    $("#txtstd")[0].value = string[1];
		}


    function rdoclick(ratio) {
        if (ratio == "1") {
            $('#ddldivision').val("0");
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            //                $('#txtstudentcode')[0].value = "";
            deleteRow('autocompleteTable');
        }
        else {
            $('#ddldivision').val("0");
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#Button1').val('UPDATE').html;
            //                $('#txtstudentcode')[0].value = "";
            deleteRow('autocompleteTable');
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
    function OnRadioClick(ratio) {
        debugger;
        
                   
        if (ratio.value == "2") {

            fnGetExistingDetails();
            $('#Button5')[0].value = "Update";
           
        }
        else {
            $('#Button5')[0].value = "submit";
        }
    }


    function fninsertdate() {
        debugger;
        if ($("input[name='radiobutton']:checked").val() == "1") {
            if ($("#txtsubjectcodecode")[0].value == "") {
                jAlert("Please Enter Subject Name", "Message", function (r) {
                });
                return false;
            }

            if ($('#ddlbatch option:selected').val() == "") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select Standard', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
            }

            if ($('#ddlsemester option:selected').val() == "") {
                jAlert('Please select Standard', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
            } 
        }


        var ListDetails = [$('#ddlbatch option:selected').text(),
                                               $('#ddlclass option:selected').text(),
                                               $('#ddlsemester option:selected').val(),
                                               $("input[name='radiobutton']:checked").val(),
                                              $('#txtsubjectcodecode')[0].value,
                                              $('#txtSubUpdate')[0].value,
                                               $('#hiddenSubid')[0].value

										];

        var jsonText = JSON.stringify({ ilist: ListDetails });
        $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "MCQSubjectMaster.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
						                    if (msg.d == "100") {
						                        jAlert('Student SUbject Details Submitted', 'Information Message', function (r) {
						                        });
						                    }
						                    else if (msg.d == "-100") {

						                        jAlert('Student Subject Details Not  Inserted', 'Information Message', function (r) {
						                        });
						                    }

						                    else if (msg.d == "200") {

						                        jAlert('Student Subject Details Updated', 'Information Message', function (r) {
						                        });
						                    }
						                    else {
						                        jAlert('Student Subject Details Not Updated', 'Information Message', function (r) {
						                        });
                                            
                                            }


						                }
						            }
						        }
						    },
						    error: function (msg) {
						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
						            //					   $(control).focus();
						        });
						        return;
						    }
						});
    }





    function fnGetExistingDetails(sub_id) {

      
        var ListDetails = [$('#ddlbatch option:selected').text(),
                                               $('#ddlclass option:selected').text(),
                                               $('#ddlsemester option:selected').val(),
                                               $("input[name='radiobutton']:checked").val(),
                                              $('#txtsubjectcodecode')[0].value,
                                              sub_id

										];
                                         var jsonText = JSON.stringify({ ilist: ListDetails });

                                         $.ajax({
                                             type: "POST",
                                             url: "MCQSubjectMaster.aspx/GetExistingMCQDetails",
                                             data: jsonText,
                                             contentType: "application/json; charset=utf-8",
                                             dataType: "json",
                                             success: function (msg) {
                                                 debugger;
                                                 if (msg.d.length > 0) {

                                                     if (sub_id != null) {
                                                         $('#table1').show();
                                                         deleteRow('autocompleteTable');
                                                         $('#autocompleteTable').hide();
                                                         AssignvalueTextBoxes(msg.d[0]);


                                                     } else {

                                                         $('#table2').hide();
                                                         deleteRow('autocompleteTable');
                                                         $('#autocompleteTable').show();
                                                         addTableRow('#autocompleteTable', msg);
                                                         // $('#Button5')[0].value = "Update";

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



                                     function AssignvalueTextBoxes(item) {
                                         debugger;

                                         $('#txtSubUpdate')[0].value = item.McqSubject;
                                        
                                     }

    //add /del col in table
                                     function addTableRow(jQtable, msg) {
                                         debugger;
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
                    debugger;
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
                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].McqSemester;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].McqSubject;
                            tds += "</td>";
                            break;
                        //                        case 5: 
                        //                            tds += "<td style='width:5%;'align='center' >"; 
                        //                            var Access = '<%= Session["Access"] %>'; 
                        //                            var username = '<%= Session["UserName"] %>' 
                        //                            if ($('input[name=radiobutton]:checked').val() == "2") { 
                        //                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") $('#btnsubmit').prop('disabled', null); 
                        //                                tds += "<a href='#' onclick='Update(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>" 

                        //                            } 
                        //                            break; 

                        //                        case 6: 
                        //                            tds += "<td style='width:5%;'align='center' >"; 
                        //                            var Access = '<%= Session["Access"] %>'; 
                        //                            var username = '<%= Session["UserName"] %>' 
                        //                            if ($('input[name=radiobutton]:checked').val() == "2") { 
                        //                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") $('#btnsubmit').prop('disabled', null); 
                        //                                tds += "<a href='#' onclick='Delete(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-remove'></span></a>" 

                        //                            } 
                        //                            break; 

                        //  case 3: 
                        //                                tds += "<td style='width:10%;' align='center'>"; 
                        //                                var username = '<%= Session["UserName"] %>'; 
                        //                                var Access = '<%= Session["Access"] %>'; 
                        //                                if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") 
                        //                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].BatchFor | msg.d[z].Division + ")' class='table-delete'></a>" 
                        //                                else 
                        //                                    tds += "<a href='#' class='table-delete'></a>" 
                        //                                tds += "</td>"; 
                        //   break; 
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

    function fngetdataforEntry() {
        debugger;

        $('#wait').show();
        debugger;
        $('#autocompleteTable').show();
        deleteRow('autocompleteTable');
        if ($('#ddlbatch option:selected').val() == "0") {
            jAlert('Please select Section', 'Information Message', function (r) {
                $('#ddlbatch').focus();
               // document.body.style.cursor = "default";
                $('#wait').hide();
            });
            return;
        }
       // document.body.style.cursor = "wait";
        //            $('#btnsubmit').attr('disabled', 'disabled');
        $.ajax
            ({
                type: "POST",
                url: "MCQSubjectMasterReport.aspx/GetMCQDetailsReport",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg);
                   // document.body.style.cursor = "default";
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                }
            });
    }


//    function Update(CLASS_ID) {
//        var ListDetails = [CLASS_ID,
//                            //$('#txtSubUpdate').val()
//										];

//        var jsonText = JSON.stringify({ ilist: ListDetails });
//        $.ajax({
//            type: "POST",
//            url: "MCQSubjectMaster.aspx/InsertupdateMarkDetails",
//            data: jsonText,
//            contentType: "application/json; charset=utf-8",
//            dataType: "json",
//            success: function (msg) {
//                if (msg.d.length > 0) {
//                    $('#table2').hide();
//                    $('#table1').show();

//                    

//                    $('#autocompleteTable').hide();
//                    jAlert('Subject Added Successfully', 'Information Message', function (r) {
//                        //                            $ ('#txtdancetype').focus();
//                    });

//                }
//                else
//                    jAlert('Record not found', 'Information Message', function (r) {
//                        //                            $ ('#txtdancetype').focus();
//                    });
//            },
//            error: function () {
//                jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchcode').focus(); });
//            }
//        });
//    }


    function Update(CLASS_ID) {
        debugger;
       
                
                    $('#table2').hide();
                    $('#table1').show();
                    $('#autocompleteTable').hide();
                    $('#hiddenSubid')[0].value = CLASS_ID;
                    fnGetExistingDetails(CLASS_ID);

                }

                function Delete(Id) {
                    debugger;
                    jConfirm('Delete?', 'Confirm Action', function (r) {
                        if (r) {
                            Delete2(Id);
                        }
                    });
                }

                function Delete2(Id) {
                    // string str=msg.d[0].Post;
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{Id: '" + Id + "'}",
                        url: "MCQSubjectMaster.aspx/Delete2",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "100") {
                                debugger;
                                jConfirm('Subject Deleted Successfully', 'Informaton Message', function (r) {
                                });
                            }
                            else {
                                jConfirm('Subject Not Deleted Successfully', 'Informaton Message', function (r) {
                                });
                            }
                          //  window.location.reload();

                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }

</script>
 <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
 <input type="hidden" id="hiddenSubid" enableviewstate="true" value='0'/>
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 Examination >>  MCQ Subject Master Report.
</span>
<%--<div class="header" style="background-color: #D6E5F5; color: #050D14;">
<input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;Addition&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;Updation&nbsp;&nbsp;&nbsp;
</div>--%>
<div class="form">
<%--<table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            </tr>
<tr>
 <td class="Label" align="right" style="width: 40%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td1" align="left" colspan="2">
                </td>
</tr>
<tr>
 <td class="Label" align="right" style="width: 40%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td2" align="left" colspan="2">
                </td>
</tr>
<tr>
<td class="Label" align="right"  style="width: 40%;">
                    Student Code &nbsp;&nbsp;
                </td>
<td>
<input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />
</td>
</tr>
<tr>
<td colspan="3" align="center">
<input id="Button1" type="button"class="btn-primary" value="Submit" onclick="getdetails();"/>
<input id="Button2" type="button"" class="btn-danger"value="Clear" onclick="rdoclick(1);"/>
<input id="Button3" type="button" style="background-color:Yellow; color:Black;"value="Exit" onclick="window.location='../Home/HomeDashboard'" />
<input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />

</td>
</tr>
</table>--%>

<%--<div class="header" style="background-color: #D6E5F5; color: #050D14;">
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp; &nbsp;&nbsp;&nbsp; 
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);">&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);">&nbsp;&nbsp;UPDATION
    </div>--%>

<table class="data-table" style="width: 100%;" id="table2">
            <tbody><tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>


             <tr>
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select class="form-control input-sm ddlbox" id="ddlsemester" style="width: 150px;" >
                        <option value="3">FIRST UNIT TEST</option>
                        <option value="1">FIRST Semester</option>
                        <option value="4">SECOND UNIT TEST</option>
                        <option value="2">SECOND Semester</option>
                    </select>
                    </select>
                </td>

                <%--<td class="Label" align="right" style="width: 15px;">
                    Subject&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <input id="txtsubjectcodecode" style="width:148px;"  
        class="form-control input-sm" placeholder="Enter Subject" />
                </td>--%>
            </tr>


            <tr>
                <td align="center" colspan="6">
                <input id="Button1" type="button"class="btn-primary" value="Submit" onclick="fngetdataforEntry();"/>
<input id="Button2" type="button"" class="btn-danger"value="Clear" onclick="rdoclick(1);"/>
<input id="Button3" type="button" style="background-color:Yellow; color:Black;"value="Exit" onclick="window.location='../Home/HomeDashboard'" />
<%--<input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />--%>
                  
                </td>
            </tr>
            </tbody>
            </table>



<%--<table align="center" class="table table-condensed table-bordered data-table" style="width: 100%;" id="autocompleteTable">
<tr>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Sr No.
</td>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
Standard/Div
</td>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Roll No
</td>
<td style="width:07%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Student Code
</td>
<td style="width:18%;color:#2A11CB ;ont-family:Book Antiqua;font-weight:bold;" align="center">
Student Name
</td>
<td style="width:40%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Student Address
</td>
</tr>
</table>--%>

<table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none;">
            <tr>
                <td style="width: 5%; color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Section </b>
                </td>
                  <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Standard </b>
                </td>
                <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Semester  </b>
                </td>
                <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Subject Name</b>
                </td>
                
            </tr>
        </table>

        <table class="table table-striped table-condensed" width="100%" style="display: none;" id="table1">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 50%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtSubUpdate" style="width:200px;" class="form-control input-sm" />
                </td>
                <td class="Label" align="left" style="width: 50%;">
                   Please Enter Subject Name
                </td>
            </tr>
            
            <tr>
                <td align="center" colspan="6">
                <input id="Button5" type="button" class="btn-primary btn" value="Submit" onclick="fngetdataforEntry();"/>
<input id="Button6" type="button" "="" class="btn-danger btn btn-primary" value="Clear" onclick="rdoclick(1);"/>
<input id="Button7" type="button" style="background-color:Yellow; color:Black;" value="Exit" onclick="window.location='../Home/HomeDashboard'" class="btn btn-primary"/>
    <%--<input id="Button8" type="button" class="btn-success btn btn-primary" value="Save" onclick="fninsertdate();"/>--%>
                  
                </td>
            </tr>
        </table>
</div>

 
</asp:Content>
