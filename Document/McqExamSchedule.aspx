<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="McqExamSchedule.aspx.cs" Inherits="Master_AadharCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">


     $(document).ready(function () {
        

         fngetbatchcode("3");
         $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         debugger;

         $("#txtDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

         $("#txtstartTime").mask("99:99", { placeholder: 'HH:MM' });
         $("#txtendTime").mask("99:99", { placeholder: 'HH:MM' });

         $('#ddlbatch').bind('change', function () {
             fngetStandard($('#ddlbatch option:selected').text());
         });

         $('#ddlclass').bind("change", function () {
             if ($(this).val() != "0") {
                 fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
             }
         });
         $('#ddlbatch').focus();
     });

    function getdetails() {
        debugger;
        $.ajax({
            type: "POST",
            url: "McqExamSchedule.aspx/getstudent",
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

//    function fninsertdate() {
//        debugger;
//        var table = document.getElementById('autocompleteTable');

//        var count = table.rows.length;

//        if ($('#ddlbatch option:selected').val() == "0") {
//            jAlert('Please select Section', 'Information Message', function (r) {
//                $('#txtbatchCode').focus();
//            });
//        }
//        var result;
//        var rows = $('#autocompleteTable tr:gt(0)');
//        rows.each(function (index) {
//            debugger;
//            var admissiondate = "";
//            $(this).children("td").each(function () {
//                debugger;
//                if (this.childNodes.length > 0) {
//                    if (this.childNodes[0].type == "text") {
//                        debugger;
//                        if (this.childNodes[0].name == "grnumer") {
//                            admissiondate = this.childNodes[0].value;
//                            var splitValue = this.childNodes[0].id.split('_');
//                            if (admissiondate == "") {
//                                debugger;
//                                jAlert('PLEASE ENTER  ADMISSION DATE:', 'Information Message', function (r) {
//                                    this.childNodes[0].focus();
//                                });
//                                return;
//                            }
//                        }
//                        var ListDetails = [$('#ddlbatch option:selected').text(),
//                                               $('#ddlclass option:selected').text(),
//                                               $('#ddldivision option:selected').text(),
//                                               admissiondate,
//								               splitValue[1],
//								               splitValue[2],

//								               ,
//                                              $('#txtstudentcode')[0].value

//										];

//                        $('#btnSave').prop('disabled', 'disabled');
//                        var jsonText = JSON.stringify({ ilist: ListDetails });
//                        $.ajax
//						({
//						    type: "POST",
//						    data: jsonText,
//						    url: "StudentAddress.aspx/InsertupdateMarkDetails",
//						    contentType: "application/json; charset=utf-8",
//						    dataType: "json",
//						    success: function (msg) {
//						        if (msg.d != "") {
//						            if (msg.d != "Error") {
//						                if (msg.d != "null" && msg.d != null) {
//						                    if (msg.d == "1") {
////						                        jAlert('Student Address Details Submitted', 'Information Message', function (r) {
////						                        });
//						                    }


//						                }
//						            }
//						        }
//						    },
//						    error: function (msg) {
//						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//						            //					   $(control).focus();
//						        });
//						        return;
//						    }
//						});
//                    }
//                }
//            });
//        });
//    }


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

    function fnGetMcqSubject() {
        debugger;
        var ListDetails = [
                           $('#ddlbatch option:selected').text(),
                           $('#ddlclass option:selected').text(),
                           $('#ddlsemester option:selected').val(),
                           $("input[name='radiobutton']:checked").val(),
//                                              $('#txtsubjectcodecode')[0].value,
//                                              $('#txtSubUpdate')[0].value,
//                                               $('#hiddenSubid')[0].value
							];

        var jsonText = JSON.stringify({ ilist: ListDetails });

        $.ajax({
            type: "POST",
            url: "McqExamSchedule.aspx/GetMcqSubject",
            data: jsonText,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {

                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlMcqSubject').children('option').remove();
                        $("#ddlMcqSubject").append('<option >Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlMcqSubject").append("<option value=" + i + ">" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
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


    function fnGetMcqQuestion() {
        debugger;
        var q1, q2;

        q1 = 'What is jquery ';
        q2 = 'what is c# ';


        var v = $('#ddlMcqSubject  option:selected').val();

        switch (v) {
            case "0":// jquery
                $('#txtQuestion')[0].value = q1;
                break;
            case "1":// c#
                $('#txtQuestion')[0].value = q2;
                 break;      
        }

     }

     function fnGetMcqOptions() {
         debugger;
         var op1, op2, op3, op4;


         var v = $('#txtQuestion')[0].value;

         switch (v) {
             case "What is jquery ": // jquery
                 $('#txtop1')[0].value = 'language';
                 $('#txtop2')[0].value = 'Technology';
                 $('#txtop3')[0].value = 'Javascript Library';
                 $('#txtop4')[0].value = 'Platform';
                 break;
             case "what is c# ": // c#
                 $('#txtop1')[0].value = 'language';
                 $('#txtop2')[0].value = 'protocol';
                 $('#txtop3')[0].value = 'Hardware';
                 $('#txtop4')[0].value = 'Platform';
                 break;
         }

     }

    
     function Update(Exam_ID) {
         debugger;

         $('#hiddenQuesid')[0].value = Exam_ID;

         fnGetExistingDetails(Exam_ID);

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
             url: "McqExamSchedule.aspx/Delete2",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
             debugger
                 if (msg.d == 100) {
                     
                     jConfirm('Subject Deleted Successfully', 'Informaton Message', function (r) {
                     });
                 }
                 else {
                     jConfirm('Subject  Deleted Successfully', 'Informaton Message', function (r) {
                     });
                 }
                 //  window.location.reload();

             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     }

     function fninsertdate() {
         debugger;
         if ($("input[name='radiobutton']:checked").val() == "1") {

//             if ($("#txtQuestion")[0].value == "") {
//                 jAlert("Please Enter Subject Name", "Message", function (r) {
//                 });
//                 return false;
//             }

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
             if ($('#totalQuestion')[0].value == "") {
                 jAlert('Please enter total no. of questions.', 'Information Message', function (r) {
                     $('#totalQuestion').focus();
                 });
             }
         }

         var ListDetails = [
                            $('#ddlbatch option:selected').text(),//0
                            $('#ddlclass option:selected').text(),//1
                            $('#ddlsemester option:selected').val(),//2
                            $('#ddlMcqSubject option:selected').text(), //3
                            $("input[name='radiobutton']:checked").val(),//4
                            $('#totmarks')[0].value, //5
                            $('#txtDate')[0].value, //6
                            $('#txtstartTime')[0].value, //7
                            $('#txtendTime')[0].value, //8                                     
                            $('#hiddenQuesid')[0].value,//9
                            $('#ddlTimeFormat option:selected').text(),//10
                            $('#ddlTimeFormat2 option:selected').text(),//11
                            $('#totalQuestion')[0].value//12
                            ];

         var jsonText = JSON.stringify({ ilist: ListDetails });
         $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "McqExamSchedule.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
						                    if (msg.d == "100") {
						                        jAlert('Exam Scedule Details Submitted', 'Information Message', function (r) {
						                            window.location.reload();
						                        });
						                    }
						                    else if (msg.d == "-100") {
						                        jAlert('Exam Scedule Details Not Submitted', 'Information Message', function (r) {
						                        });
						                    }
						                    else if (msg.d == "200") {
						                        jAlert('Exam Scedule Details  Updated', 'Information Message', function (r) {
						                            window.location.reload();
						                        });
						                    }
						                    else {
						                        jAlert('Exam Scedule Details Not Submitted', 'Information Message', function (r) {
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

		function OnRadioClick(ratio) {
		    debugger;

		    if (ratio.value == "2") {

		        fnGetExistingDetails();
		        $('#Button1')[0].value = "Update";

		    }
		    else {
		        $('#Button1')[0].value = "submit";
		    }
		}



		function fnGetExistingDetails(Exam_id) {
		    debugger;
		    var ListDetails = [$('#ddlbatch option:selected').text(),
                                               $('#ddlclass option:selected').text(),
                                               $('#ddlsemester option:selected').val(),
                                               $("input[name='radiobutton']:checked").val(),
		    // $('#txtsubjectcodecode')[0].value
                                             Exam_id
										];

		    var jsonText = JSON.stringify({ ilist: ListDetails });

		    $.ajax({
		        type: "POST",
		        url: "McqExamSchedule.aspx/GetExistingMCQExamScheduleDetails",
		        data: jsonText,
		        contentType: "application/json; charset=utf-8",
		        dataType: "json",
		        success: function (msg) {
		            debugger;
		            if (msg.d.length > 0) {

		                if (Exam_id != null) {
		                                        $('#table2').show();
		                                        deleteRow('autocompleteTable');
		                                        $('#autocompleteTable').hide();
		                                        AssignvalueTextBoxes(msg.d[0]);
		                                    } 
                                            else {
		                                        $('#table2').hide();
		                                        deleteRow('autocompleteTable');

		                                        $('#autocompleteTable').show();
		                                        addTableRow('#autocompleteTable', msg);
		                                       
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

            $('#ddlbatch').children('option').remove();
           // $("#ddlbatch").append('<option value="0">Select</option>');
            $("#ddlbatch").append("<option>" + item.BatchCode + "</option>");

            $('#ddlclass').children('option').remove();
           // $("#ddlclass").append('<option value="0">Select</option>');
            $("#ddlclass").append("<option>" + item.strClass + "</option>");

            $('#ddlsemester').children('option').remove();
           // $("#ddlsemester").append('<option value="0">Select</option>');
            $("#ddlsemester").append("<option>" + item.McqSemester + "</option>");

            $('#ddlMcqSubject').children('option').remove();
           // $("#ddlMcqSubject").append('<option value="0">Select</option>');
            $("#ddlMcqSubject").append("<option>" + item.McqSubject + "</option>");

           // $('#ddlTimeFormat').children('option').remove();
            // $("#ddlMcqSubject").append('<option value="0">Select</option>');
            $("#ddlTimeFormat").append("<option selected='selected'>" + item.AM + "</option>");

           // $('#ddlTimeFormat2').children('option').remove();
            // $("#ddlMcqSubject").append('<option value="0">Select</option>');
            $("#ddlTimeFormat2").append("<option selected='selected'>" + item.PM + "</option>");

            //  $('#txtQuestion')[0].value = item.Question;
            $('#totmarks')[0].value = item.option_A;
            $('#txtDate')[0].value = item.option_B;
            $('#txtstartTime')[0].value = item.option_c;
            $('#txtendTime')[0].value = item.option_D;

            $('#totalQuestion')[0].value = item._StuAge;

//            $('#ddlCommAns').children('option').remove();
//            // $("#ddlbatch").append('<option value="0">Select</option>');
//            $("#ddlCommAns").append("<option>" + item.Answer + "</option>");
               
               }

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
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z].BatchCode;
		                        tds += "</td>";
		                        break;
		                    case 2:
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z].strClass;
		                        tds += "</td>";
		                        break;
		                    case 3:
		                        tds += "<td style='width:10%;'align='left' >";
		                        tds += msg.d[z].McqSemester;
		                        tds += "</td>";
		                        break;
		                    case 4:
		                        tds += "<td style='width:10%;'align='left' >";
		                        tds += msg.d[z].McqSubject;
		                        tds += "</td>";
		                        break;

		                    case 5:
		                        tds += "<td style='width:07%;'align='left' >";
		                        tds += msg.d[z].option_A;
		                        tds += "</td>";
		                        break;

		                    case 6:
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z].option_B;
		                        tds += "</td>";
		                        break;
		                    case 7:
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z].option_c;
		                        tds += "</td>";
		                        break;
		                    case 8:
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z].option_D;
		                        tds += "</td>";
		                        break;

		                    case 9:
		                        tds += "<td style='width:5%;'align='left' >";
		                        tds += msg.d[z]._StuAge;
		                        tds += "</td>";
		                        break;		                   

		                    case 10:
		                        tds += "<td style='width:5%;'align='center' >";
		                        var Access = '<%= Session["Access"] %>';
		                        var username = '<%= Session["UserName"] %>'
		                        if ($('input[name=radiobutton]:checked').val() == "2") {
		                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") $('#btnsubmit').prop('disabled', null);
		                            tds += "<a href='#' onclick='Update(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"

		                        }
		                        break;

		                    case 11:
		                        tds += "<td style='width:5%;'align='center' >";
		                        var Access = '<%= Session["Access"] %>';
		                        var username = '<%= Session["UserName"] %>'
		                        if ($('input[name=radiobutton]:checked').val() == "2") {
		                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") $('#btnsubmit').prop('disabled', null);
		                            tds += "<a href='#' onclick='Delete(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-remove'></span></a>"

		                        }
		                        break;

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


		


</script>
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
<input type="hidden" id="hiddenQuesid" /> 
 Examination >> Mcq Exam Schedule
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
<div class="header" style=" color: white; padding-left:0px;">
<center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);">&nbsp;&nbsp;ADD&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);">&nbsp;&nbsp;UPDATE</center>
    </div>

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
                    <select class="form-control input-sm ddlbox" id="ddlsemester" style="width: 150px;" onchange="fnGetMcqSubject();">
                    <option value="0">SELECT</option>
                        <option value="3">FIRST UNIT TEST</option>
                        <option value="1">FIRST Semester</option>
                        <option value="4">SECOND UNIT TEST</option>
                        <option value="2">SECOND Semester</option>
                    </select>
                    
                </td>

                <td class="Label" align="right" style="width: 15px;">
                    Subject&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                      <select class="form-control input-sm ddlbox" id="ddlMcqSubject" style="width: 150px;" >
                       <%-- <option value="3">FIRST UNIT TEST</option>
                        <option value="1">FIRST Semester</option>
                        <option value="4">SECOND UNIT TEST</option>
                        <option value="2">SECOND Semester</option>--%>
                    </select>
                </td>
            </tr>


            <%--<tr>
                <td class="Label" align="right">
                    Question&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="10">
                    <input id="txtQuestion" style="width:505px;height:30px; text-transform:uppercase;"  class="form-control input-sm"   />
                </td>

                
            </tr>--%>

            <tr>
                <td class="Label" align="right">
                   Total Marks : &nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                     <input name="totmarksname" id="totmarks" type="text" class="form-control input-sm" style="width:130px;">                    
                </td>

                <td class="Label" align="right">
                    Scheduled Date : &nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                     <input name="date" id="txtDate" type="text" onfocus="DoFocus(this);" class="form-control input-sm" style="width:130px;">

                </td>
            </tr>

            <tr>
            <td class="Label" align="right">
                   Start Time : &nbsp;&nbsp;
                </td>
            <td>
                <div class="input-group">
                <span>
                         
 <input name="starttime" id="txtstartTime" type="text" class="form-control input-sm" style="width:80px;">
                 <span style="display:inline-block;">&nbsp;-&nbsp;<span style="display:inline-block;">

<select id="ddlTimeFormat" style="width: 65px; display: inline;font-weight:bold; font-family: Book Antiqua;" class="form-control input-sm ddlbox">
                                <option id="1"  style="display: block;">AM</option>
                                <option id="2">PM</option>
                            </select>
    </span></span></span>
         		</div>
                </td>

                <td class="Label" align="right">
                   End Time : &nbsp;&nbsp;
                </td>
                <td>
                <div class="input-group">
                <span>
                         
  <input name="endtime" id="txtendTime" type="text" class="form-control input-sm" style="width:80px;">
                 <span style="display:inline-block;">&nbsp;-&nbsp;<span style="display:inline-block;">
  <select id="ddlTimeFormat2" style="width: 65px; display: inline;font-weight:bold; font-family: Book Antiqua;" class="form-control input-sm ddlbox">
    <option id="Option1" style="display: block;">AM</option>
                                <option id="Option2">PM</option>
                            </select>
    </span></span></span>

     
     <tr>
     <td style="text-align:right">Total No. Of Question's</td>
     <td><input type="text" id="totalQuestion" class="form-control input-sm" style="width:80px;"/></td>
     </tr>

         		</div>
				</td>                        
            </tr>

            <%--<tr>
                <td class="Label" align="right">
                    Correct Answers :&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="10">
                   <select class="form-control input-sm ddlbox" id="ddlCommAns" style="width: 150px;" ">
                   <option value="0">Select</option>
                        <option value="1">Option-A</option>
                        <option value="2">Option-B</option>
                        <option value="3">Option-C</option>
                        <option value="4">Option-D</option>
                    </select>
                </td>

                
            </tr>--%>

            <tr>
                <td align="center" colspan="6">
                <input id="Button1" type="button"class="btn-primary" value="Submit" onclick="fninsertdate();"/>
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

<table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:100%;display: none;">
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
                <td style="width: 10%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Semester </b>
                </td>
                <td style="width:10%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Subject </b>
                </td>
                   <td style="width:05%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Total Marks </b>
                </td>
                <td style="width:8%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Scheduled Date </b>
                </td>
                  <td style="width:05%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Start Time </b>
                </td>
                   <td style="width:05%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b> End Time </b>
                </td>
             
                 <td style="width:05%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b> Total No. Of Questions  </b>
                </td>

                <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Update</b>
                </td>
                <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
                    <b>Delete</b>
                </td>
                <%--<td style="width: 25%;">
                    Delete
                </td>--%>
            </tr>
        </table>  
</div> 
</asp:Content>
