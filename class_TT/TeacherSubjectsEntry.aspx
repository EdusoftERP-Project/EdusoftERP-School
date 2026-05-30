<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TeacherSubjectsEntry.aspx.cs" Inherits="Entry_TeacherSubjectsEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {

            GetBankList1();
            Getsubject1();
            var Controlarr = new Array("#btnsubmit", "", "");
            fnAccessApply(Controlarr);
            getttteacher();
            var array;
            // setInterval("location.reload();", 5000);
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            $('#table2').hide();
            $('.table5').hide();
            $('#btnsubmit1').hide();

            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                deleteRow('table2');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    GetSubject("0");
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddldivision').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#ddldivision')[0].value != "")
                        $('#txtteacher').focus();
                }
            });
            $('#txtteacher').bind('keydown', function (e) {
                if ($('#txtteacher')[0].value != "") {
                    if ($('#txtteacher')[0].value.length >= 1) {
                        //					if ($('input[name=radiobutton]:checked').val() == "1") 
                        //					{
                        fngetTeacherNameOnKeyPress($('#txtteacher'));
                        //					}
                    }
                }
            });
            $('#ddlbatchcode').bind('change', function () {
                deleteRow('table2');
                if ($(this).val() != "0") {
                    fnGetExistingDetails("0");
                }
            });
        });
        function GetSubject(selectval) {
            debugger;
            var x = 0;
            $.ajax
		({
		    type: "POST",
		    url: "TeacherSubjectsEntry.aspx/GetSubjectType",
		    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            debugger;
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.ID);
		            });
		            $('#ddlsubjectCode').val(selectval);
		        }
		        else {
		            jAlert('Record not found', 'Error Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }
        function fnenternewkeyword(Division) {
            if ($('#ddlclass option:selected')[0].text != "Select") {
                fngetDivison1($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text, Division);
            }
        }
        function fngetDivison1(batch, standard, Division) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#ddldivision').children('option').remove();
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        for (var i = 0; i < msg.d.length; i++)
                            $("#ddldivision").append("<option value='" + (msg.d[i].Division) + "'>" + (msg.d[i].Division) + "</option>");
                        if (Division != "0")
                            $('#ddldivision')[0].value = Division;
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error in book type', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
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

        function Update(CollgCode) {
            //$('#btnsubmit').hide();
            debugger;
            $.ajax
              ({
                  type: "POST",
                  url: "TeacherSubjectsEntry.aspx/GetExistingBatchDetails",
                  data: "{Teacherid:'" + CollgCode + "'}",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      if (msg.d.length > 0) {
                          $('#table2').show();
                          $('#autocompleteTable').hide();
                          
                          AssignvalueTextBoxes(msg.d[0]);

                      }
                      else
                          jAlert('Record not found', 'Information Message', function (r) {

                          });
                  },
                  error: function () {
                      jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                  }
              });
          }


        function Clear() {
            location.reload();
        }


        function AssignvalueTextBoxes(item) {
        debugger;
            $('#hiddenteacherCode')[0].value = item.ID;
            $('#hiddenteacherid')[0].value = item.CollgCode;
            $('#ddlbatch')[0].value = item.FatherName;
            $('#ddlBank')[0].value = item.Name;
            $('#ddlclass').children('option').remove();
            $('#ddlclass')[0].value = item.SurName;
            $('#ddlclass').children('option').remove();
            $('#ddldivision')[0].value = item.GRNumber;
           
            $("#ddlclass").append("<option>" + (item.SurName) + "</option>");
            
            //$('#ddldivision').children('option').remove();
            //$("#ddldivision").append("<option value='" + item.FormNumber + "'>" + (item.FormNumber) + "</option>");

            $('#ddlbank1').children('option').remove();
            $("#ddlbank1").append("<option value='" + item.ID + "'>" + (item.Name) + "</option>");
            //$('#ddlbank1')[0].value = item.Name;

            $('#ddlsub1').children('option').remove();
            $("#ddlsub1").append("<option value='" + item.Month + "'>" + (item.FormNumber) + "</option>");
            //$('#ddlsub1')[0].value = item.FormNumber;
            GetBankList1();
            
            fnenternewkeyword(item.GRNumber);
          
            $('#table1').show();
            $('#table2').hide();
            $('.table3').hide();
           // $('.table4').show();
            //$('#CodeTable').hide();
            $('.table5').show();
            $('#btnsubmit').hide();
            $('#btnsubmit1').show();
        }

        function fngetTeacherNameOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "TeacherSubjectsEntry.aspx/GetTeacherNameOnKeyEnter",
                    data: "{TeacherName:'" + $('#ddlBank  option:selected')[0].val + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete
					({
					    source: msg.d,
					    selectFirst: true,
					    select: function (event, ui) {
					        var loc_array = $('#ddlBank')[0].value.split('|');
					        $('#ddlBank')[0].value = LTrim(RTrim(loc_array[1]));
					        $('#hiddenteacherid')[0].value = LTrim(RTrim(loc_array[0]));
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
        function fngetSubjectCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "TeacherSubjectsEntry.aspx/GetSubjectCodewithbatchid",
		    data: "{batch:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete({ source: msg.d,
		            select: function (event, ui) {
		                var loc_array = ui.item.value.split('|');
		                $(control)[0].value = LTrim(RTrim(loc_array[1]));
		                $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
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
        function fninsert() {
            debugger;
//            if ($('#ddlsubjectCode').val() == "0") {
//                jAlert('Please select subject', 'Information Message', function (r) {
//                    $('#ddlsubjectCode').focus();
//                });
//                return;
//            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class.', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddldivision option:selected').val() == "0") {
                jAlert('Please select division.', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }
            if ($('#ddlBank option:selected').val() == "0") {
                jAlert('Please enter teacher name', 'Information Message', function (r) {
                    $('#ddlBank').focus();
                });
                return;
            }
            var ListDetails = [ 
		   $('#ddlbatch option:selected').val(),
		   $('#ddlbank_ option:selected').val(),
		   $('#ddlclass option:selected').val(), //2
		   $('input[name=radiobutton]:checked').val(),
		   $('#ddldivision option:selected').text(),
			$('#ddlsub_ option:selected').val(), //5
			$('#hiddenteacherid')[0].value, //code
			$('#hiddenSubjectCode')[0].value, //7             
			$('#hiddenteacherCode')[0].value,
         $('#ddlsubjectCode').find('option:selected').text()
		]
            $('#btnsubmit').attr('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "TeacherSubjectsEntry.aspx/InsertupdateTeacherSubjectDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Record already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                    });
                                    break;
                                case "-2":
                                    jAlert('Record does not exist.', 'Information Message', function (r) {

                                    });
                                    break;
                                case "100":
                                    jAlert('Record inserted.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");
                                    });
                                    break;
                                case "50":
                                    jAlert('Record updated.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");                                        
                                    });
                                    break;
                                default:
                                    jAlert('Record not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting teacher details', 'Error Message', function (r) {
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
        function OnRadioClick(radio) {
            debugger;
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlsubjectCode').val("0");
            $('#ddlBank')[0].value = "";
            $('#table2').hide();
            $('.table5').hide();
            $('#ddlclass')[0].value = "";
            $('#ddlbatch').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
           // $('#txtteacher')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            var Access = '<%= Session["Access"] %>';
           // if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                // $('#btnsubmit')[0].value = "Update";
                $('#table2').show();
                $('#table1').hide();
                $('.table3').hide();
                $('.table4').hide();
                $('#btnsubmit1').show();
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#ddlbatch').focus();
                $('#btnsubmit1')[0].value = "UPDATE";
                fnGetExistingExpenditureDetails("0");
                $('#btnsubmit').hide();
                $('#btnsubmit1').hide();
                $("#ddlbatch").prop("disabled", true);
                $("#ddlclass").prop("disabled", true);
                $("#ddldivision").prop("disabled", true);
                $("#ddlsub1").prop("disabled", true);
            }
            else {
                $('#btnsubmit').hide();
                $('#btnsubmit1')[0].value = "UPDATE";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#table2').hide();
                $('#ddlbatch').val("0");
                $("#autocompleteTable").hide();
                $('#table1').show();
//                $('#table3').hide();
//                $('#table4').hide();
              
                $('#ddlbatch').focus();
                window.location.reload();
            }
        }
        function OnChangecheckbox(checkbox) {
            $('#ddlsubjectCode').val("0");
            $('#txtdivision')[0].value = "";
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#txtteacher')[0].value = "";
            $('#trsecondaryexam').show();
        }
        function OnDelete(ID) {
            jConfirm('Are you sure, you want to delete this record ?', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebatch(ID);
                }
            });
        }

        function fnGetExistingExpenditureDetails() {
            debugger;
            $('#table2').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/GetExistingExpenditureDetailsforAddtable",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        // $('#div1').hide();
                        $('#table2').show();
                        $('#btnexit').hide();
                        $('#btnclear').hide();
                        
                        // assignmentvalue(msg.d[0]);
                        deleteRow('table2');
                        addTableRow('#table2', msg);



                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }


        


        function addTableRow(jQtable, msg) {
            deleteRow('table2');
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
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].FormNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                //tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
                                tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + ")' class='table-edit'></a>"
                                tds += "</td>";
                                break;
    
                            
                               
                               case 7:               
                                      tds += "<td style='width:5%;' align='right'>";               
                                      var username = '<%= Session["UserName"] %>'               
                                      var Access = '<%= Session["Access"] %>';               
                                if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") || username.toLowerCase() == "admin" || username.toLowerCase() == "superadmin")
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].CollgCode+")' class='table-delete'></a>"
                                      else               
                                            tds += "<a href='#' class='table-delete'></a>"               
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
        function PromptAlert(code) {
            jConfirm('Are u sure, wants to delete this Details', 'Prompt for deletion', function (r) {
                if (r) {
                    fnDeleteAcadmicYear(code);
                }
            });
        }
        function fnDeleteAcadmicYear(code) {
            $.ajax({
                type: "POST",
                data: "{code:'" + code + "'}",
                url: "TeacherSubjectsEntry.aspx/Deletedetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (code == "50") {
                            jAlert('Record not deleted', 'Information Message', function (r) {
                                //fnGetExistingDetails("0");
                                fnGetExistingExpenditureDetails();
                            });
                        }
                        else {
                            jAlert('Record deleted', 'Information Message', function (r) {
                                //fnGetExistingDetails("0");
                                fnGetExistingExpenditureDetails();
                            });
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {

                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }

        function getcls() {
            debugger;
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/getstandart",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatchcode option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#dclass').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#dclass').append("<option>" + (msg.d[i].Classname).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }




        function GetBankList(count) {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TeacherSubjectsEntry.aspx/GetBankList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "[]") {
                        jAlert("Please create Teacher Master first", "Message", function (r) {
                        });
                    }
                    else {
                        debugger;
                        $("#ddlbank_" + count + "").append("<option value='0'>--Select--</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlbank_" + count + "").append("<option value='" + obj.Staff_ID + "'>" + obj.Name + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }

        function GetBankList1() {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TeacherSubjectsEntry.aspx/GetBankList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "[]") {
                        jAlert("Please create Author Master first", "Message", function (r) {
                        });
                    }
                    else {
                        debugger;
//                        $("#ddlbank1" ).append("<option value='0'>--Select--</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlbank1" ).append("<option value='" + obj.Staff_ID + "'>" + obj.Name + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }

        function Getsubject(count) {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TeacherSubjectsEntry.aspx/Getsubject",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "[]") {
                        jAlert("Please create Author Master first", "Message", function (r) {
                        });
                    }
                    else {
                        debugger;
                        $("#ddlsub_" + count + "").append("<option value='0'>--Select--</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlsub_" + count + "").append("<option value='" + obj.id + "'>" + obj.subject_name + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }

        function Getsubject1() {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TeacherSubjectsEntry.aspx/Getsubject",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "[]") {
                        jAlert("Please create Author Master first", "Message", function (r) {
                        });
                    }
                    else {
                        debugger;
                       
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlsub1" ).append("<option value='" + obj.id + "'>" + obj.subject_name + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }

        function addTableRowCodeTable(jQtable, count) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            var count = table.rows.length ;

//            if (count > 5) {
//                jAlert("Maximum Four Authors are Aloowed", "Message", function (r) {
//                });
//                return false;
//            }

            jQtable.each(function () {

                debugger;
                var $table = $(this);
                // Number of td's in the last table row         
                var n = 6;

                var tds;

                if (((count) % 2) === 0)

                    tds = "<tr class='odd'>";
                else

                    tds = "<tr class='even'>";


                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:10%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            Getsubject(count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>"+count+"</td>";
                            break;
                        case 2:
                            tds += "<td style='width:40%;'align='center'>";
                            //tds += count;
                            tds += "<select type='select' name='sub' id='ddlsub_" + count + "' class='form-control input-sm' style='width:80%; '>";
                            tds += "</select>";
                            tds += "</td>";
                            break;
                        case 3:
                            //tds += "<td style='width:5%;'align='center'>";
                            //tds += createcheckBox(count, "_" + count);
                            GetBankList(count);
                            //tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:40%;'align='center'>";
                            //tds += count;
                            tds += "<select type='select' name='teacher' id='ddlbank_" + count + "' class='form-control input-sm'style='width:80%; '>";
                            tds += "</select>";
                            tds += "</td>";
                            break;
//                        case 5:
//                            debugger;
//                            tds += "<td style='width:7%;'align='center' >";
//                            //tds += "<input  type='submit' name='button' id='buttonsubmit' value='Save' class='btn btn-success' onclick='insertupdateremark(" + msg.d[z].StudentCode  +")'>";
//                            tds += "<a name='button' href='#' id='buttonsubmit' value='Save' class='btn btn-success' >SAVE</a>";
//                           
//                            tds += "</td>";
//                            break;
                       
                       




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



        function deleteRowCodeTable(tableID, isCheck) {
            debugger;
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 0; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 0) {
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

            } catch (e) {
                alert(e);
            }
        }

//        function getdiv() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "TeacherSubjectsEntry.aspx/getdivision",
//                contentType: "application/json;charset=utf-8",
//                data: "{Batch:'" + $('#dbatchcode option:selected').val() + "',Class:'" + $('#dclass option:selected').val() + "'}",
//                dataType: "json",
//                success: function (msg) {
//                    if (msg.d.length > 0 || msg.d[0] != "") {
//                        $('#ddivision').empty().append('<option selected value="0">Select</option>');
//                        for (var i = 0; i < msg.d.length; i++) {
//                            $('#ddivision').append("<option>" + (msg.d[i].Division).toUpperCase() + "</option>");
//                        }
//                    }
//                },
//                error: function () {

//                }
//            });
//        }
        function getttteacher() {
            debugger;
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/getexistingteacher",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatchcode option:selected').val() + "',Class:'" + $('#dclass option:selected').val() + "',Division:'" + $('#ddivision option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg != null || msg != "") {
                        if (msg.d.length > 0) {
                            $('#table2').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#table2').show();
                                $('#table2').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.BatchCode + "</td><td align='center'>" + item.Classname + "</td><td align='center'>" + item.Division + "</td><td align='center'>" + item.Subject + "</td><td align='center'>" + item.Name + "</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=updatedetails('" + encodeURI(item.BatchCode) + "','" + item.Classname + "','" + item.Division + "','" + encodeURI(item.Subject) + "','" + encodeURI(item.Name) + "');>Edit</button></td></tr>");
                            });
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message');
                    }
                },
                error: function () {
                    jAlert('Record not found', 'Information Message');
                }
            });

        }





        //================================================START INSERT=====================================================================


        function fninsertcourse() {
            debugger;
            $('#wait').show();
            var table = document.getElementById('CodeTable');
            var count = table.rows.length

            if (count == 0) {
                alert('Please add course details.');
                return;
            }
            debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#wait').hide();
                    $('#ddlbatch').focus();
                });
                return;
            }
            debugger;
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard.', 'Information Message', function (r) {
                });
                $('#wait').hide();
                $('#ddlclass').focus();
                return;
            }
            debugger;
            if ($('#ddldivision option:selected').val() == "0") {
                jAlert('Please select division.', 'Information Message', function (r) {
                });
                $('#wait').hide();
                $('#ddldivision').focus();
                return;
            }
            debugger;
            var result;

            var rows = $("#CodeTable tr:gt(0)");
//            if ($('input[name=radiobutton]:checked').val() == "2") {
//                FunctionDelete();
//            }
            rows.each(function (index) {
                debugger;
                var  sub = "", tech = "";
                $(this).children("td").each(function () {
                    debugger;
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "select-one") {
                            //                            if (this.childNodes[0].name == "sr") {
                            //                                sr = this.childNodes[0].value;
                            //                                if (sr == "") {
                            //                                    jAlert('Please enter code', 'Information Message', function (r) {
                            //                                        this.childNodes[0].focus();
                            //                                    });
                            //                                    return;
                            //                                }
                            //                            }
                            if (this.childNodes[0].name == "sub") {

                                sub = this.childNodes[0].value;
                                if (sub == "") {
                                    jAlert('Please enter subject code', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "teacher") {

                                tech = this.childNodes[0].value;
                                if (tech == "") {
                                    jAlert('Please enter day to day observation marks', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }

                            if (sub != "" && tech != "") {
                                debugger;   
                                var rtn = "success";
                                var ListDetails = [
							$('#ddlbatch option:selected').val(),          //0
                            $('#ddlclass option:selected').val(),          //1
                            $('#ddldivision option:selected').text(),      //2
							sub,                                           //3
							tech,                                          //4
                            $('input[name=radiobutton]:checked').val(),    //5
                           

                           
                            ];
                                $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "TeacherSubjectsEntry.aspx/InsertupdateTeacherSubjectDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function (msg) {

                                        if (msg.d == "-2") {
                                            $('#btnsubmit').prop('disabled', 'disabled');
                                            result = "1";
                                            $('#wait').hide();
                                        } else {
                                            $('#btnsubmit').prop('disabled', 'disabled');
                                            result = msg.d;
                                            $('#wait').hide();
                                        }
                                    },
                                    error: function (msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                            $('#wait').hide();
                                        });
                                        //  $('#wait').hide();
                                        return;
                                    }
                                });
                            }
                        }
                    }
                });
            });
            //            e.StopProgation;

            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subject already exists or Subject code already exists .', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtcode').focus();
                                $('#wait').hide();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Record inserted.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                case "2":
                                    jAlert('Record  updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                default:
                                    jAlert('Record  not updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Please add teacher for subject', 'Alert', function (r) {
                            $('#wait').hide();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Please add teacher for subject', 'Alert', function (r) {
                        $('#wait').hide();
                    });
                    return;
                }
            }
            else {
                jAlert('Sorry Technical issue please inform administrator', 'Error Message', function (r) {
                    $('#wait').hide();
                });
                return;
            }
        }







        //================================================END INSERT=====================================================================





        //=======================================start delete========================================================================

        function FunctionDelete() {
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/FunctionDelete",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Section:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
        }




        //==============================================end delete=====================================================================



        // ============================================start update=========================================================================


        function fnupdate() {
            debugger;
            if ($('#ddlsub1')[0].value == "") {
                jAlert('Please Select Subject', 'Information Message', function (r) {
                    $('#ddlsub1').focus();
                });
                return;
            }
            if ($('#ddlbank1')[0].value == "") {
                jAlert('Please Select Teacher Name', 'Information Message', function (r) {
                    $('#ddlbank1').focus();
                });
                return;
            }
           
            $('#btnsubmit1').prop('disabled', 'disabled');
            var ListDetails = [
//               $('#ddlbatch option:selected').val(),          //0
//               $('#ddlclass option:selected').val(),          //1
//               $('#ddldivision option:selected').text(),      //2
//               $('#ddlsub1 option:selected').val(),           //3
//               $('#ddlbank1 option:selected').val(),          //4
//               $('input[name=radiobutton]:checked').val() ,   //5
////               $('#hiddenteacherid')[0].value()               //6


                            $('#ddlbatch option:selected').val(),          //0
                            $('#ddlclass option:selected').val(),          //1
                            $('#ddldivision option:selected').text(),      //2
							$('#ddlsub1 option:selected').val(),           //3
							$('#ddlbank1 option:selected').val(),          //4
                            $('input[name=radiobutton]:checked').val(),    //5
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "TeacherSubjectsEntry.aspx/InsertupdateTeacherSubjectDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
//                success: function (msg) {

//                    if (msg.d == "-2") {
//                        $('#btnsubmit1').prop('disabled', 'disabled');
//                        result = "1";
//                        $('#wait').hide();
//                    } else {
//                        $('#btnsubmit1').prop('disabled', 'disabled');
//                        result = msg.d;
//                        $('#wait').hide();
//                    }
//                },
//                error: function (msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                        $('#wait').hide();
//                    });
//                    //  $('#wait').hide();
//                    return;
//                }
//            });


                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Record already exists.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");
                                        $('#btnsubmit').prop('disabled', null);
                                    });
                                    break;
                                case "-2":
                                    jAlert('Record does not exist.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");
                                    });
                                    break;
                                case "100":
                                    jAlert('Record inserted.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");
                                    });
                                    break;
                                case "50":
                                    jAlert('Record updated.', 'Information Message', function (r) {
                                        //location.reload();
                                        location.reload("TeacherSubjectsEntry.aspx");
                                    });
                                    break;
                                default:
                                    jAlert('Record not updated.', 'Information Message', function (r) {
                                        location.reload("TeacherSubjectsEntry.aspx");
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting teacher details', 'Error Message', function (r) {
                                location.reload("TeacherSubjectsEntry.aspx");
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            location.reload("TeacherSubjectsEntry.aspx");
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        location.reload("TeacherSubjectsEntry.aspx");
                    });
                    return;
                }
            });



        }
        






       // ============================================end update===========================================================================





        function updatedetails(BatchCode, Classname, Division, Subject, Name) {
            debugger;
            $('#rbtnew').attr('checked', null);
            $('#rbtexisting').prop('checked', 'checked');
            $('#table1').hide();
            $('#autocompleteTable').hide();
            $('#table2').show();
            $('#tblbutton').show();
            $('#btnsubmit').show();
            $('#ddlbatch')[0].value = decodeURI(BatchCode);
            //$('#ddivision').empty().append('<option selected value="0">"' + Classname + '"</option>');
            var option = document.createElement('option');
            option.value = Classname;
            option.innerHTML = Classname;
            ddlclass.options.add(option);
           // $('#ddlclass option:selected').val() = Classname;
           // $('#ddlclass')[0].value = decodeURI(Classname);
            //  $('#ddldivision')[0].value = decodeURI(Division);
            var option1 = document.createElement('option');
            option1.value = Division;
            option1.innerHTML = Division;
            ddldivision.options.add(option1);
           // $('#ddldivision option:selected').val() = Division;
            $('#txtteacher')[0].value = decodeURI(Name);
            // $('#ddlsubjectCode option:selected').val() = Subject;
            var option11 = document.createElement('option');
            option11.value = Subject;
            option11.innerHTML = Subject;
            ddlsubjectCode.options.add(option11);
            //$('#ddlsubjectCode')[0].value = decodeURI(Subject);
            $('#btnsubmit')[0].value = "Update";
            $('#txtteacher').attr('disabled','disabled');


            //            $.ajax({
            //                type: "POST",
            //                url: "TeacherSubjectsEntry.aspx/updatedata",
            //                contentType: "application/json;charset=utf-8",
            //                data: "{batch:'" + BatchCode + "',clas:'" + Classname + "',division:'" + Division + "',subject:'" + Subject + "',name:'" + Name + "'}",
            //                dataType: "json",
            //                success: function (msg) {
            //                    if (msg != null) {
            //                        if (msg.d != null && msg.d != "") {
            //                           jAlert('Record updated','Information Message')
            //                        }
            //                    }
            //                },
            //                error: function (msg) { 
            //                jAlert('Record not updated','Error Message',function(r))
            //                }
            //            });
        }


        GetBankList();

    </script>
    <input type="hidden" id="hiddenteacherid" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <input type="hidden" id="hiddenteacherCode" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Class TT >> Assign Subject Teacher</span>--%>
    <div class="header" style="background-color:  LIGHTSEAGREEN; color: FloralWhite;padding-left:0px;">
        <center><label for="rbtnew">
        
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE</label></center>
    </div>
    <div class="form">
        <table id="table1" class="data-table" style="width: 100%;">
            <%--<tr>
                <td align="justify" colspan="4" valign="middle" style="padding-left: 300px;">
            <input name="degreejunior" type="checkbox" id="rbtjunior"  checked="checked" value="5" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;JUNIOR&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input name="degreejunior" type="checkbox" id="rbtsenior"  value="6" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;SENIOR&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input name="degreejunior" type="checkbox" id="rbtpreprimary"  checked="checked" value="1" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRE-PRIMARY SECTION&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input name="degreejunior" type="checkbox" id="rbtprimary" value="2" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRIMARY SECTION(1 TO 4)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input name="degreejunior" type="checkbox" id="rbtprimary2" value="3" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRIMARY SECTION II(5 TO 4)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input type="checkbox" name="degreejunior" id="rbtsecondary" value="4" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;SECONDARY
                </td>
            </tr>--%>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Section &nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
               
          
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Standard&nbsp;
                </td>
                <td style="width: 35%;">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
          
                <td class="col-sm-2" align="right" style="width: 15%; display:none; ">
                    Name of Teacher&nbsp;&nbsp;
                </td>
                <td style="width: 35%; display:none;">
                    <select id="ddlBank" class="form-control input-sm" style="width: 145px;">
                </select>
                </td>
                 <td class="Label" id="txtbatchfor" colspan="2" style="display:none;">
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right" style="width: 40%;">
                    Joining Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtjoiningDate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>   --%>
            <tr id="trsecondaryexam" style="display:none;">
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddlsubjectCode" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
        </table>        
        <table id="table2" class="data-table" align="center" style="width: auto;
            display: none;">
            <tr align="left" style="color:Blue;">
                <td style="width: 5%;">
                    <label>
                        Sr No</label>
                </td>
                <td style="width: 10%;">
                    <label>
                        Section</label>
                </td>
                <td style="width: 10%;">
                    <label>
                        Standard</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Division</label>
                </td>
                <td style="width: 10%;">
                    <label>
                        Subject</label>
                </td>
                <td style="width: 20%;">
                    <label>
                        Teacher Name</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Update</label>
                </td>
                <td style="width: 5%;">
                    Delete
                </td>
            </tr>
        </table>

<%--        =============================================================add teacher ================================================================================================--%> 
              <table class="table3"> 
                <tr>
                    <td class="" align="left">
                        <input id="plus" type="button" value="+ &nbsp;" onclick="addTableRowCodeTable('#CodeTable',0)"
                            style="height: 30px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="- &nbsp;" onclick="deleteRowCodeTable('CodeTable',0)"
                            style="height: 30px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                         <br/>
                    </td> 
                </tr>
              </table>
              <table class="data-table table4 " id="CodeTable">
                <tr >
                    <td style="width:10%;" align="center"></td>
                    <td style="width:10%;" align="center">Sr No</td>
                    <td style="width:40%;" align="center">Subject</td>
                    <td style="width:40%;" align="center">Name of the Teacher</td>
                
                </tr>
              </table>
               <table class="data-table table5 "  id="CodeTable1" style="background-color: #eee;" >
                <tr >
                    <td style="width:10%;" align="center"><input type=checkbox />
                    </td>
                    <td style="width:10%;" align="center">1.</td>
                    
                    <td style="width:40%;" align="center"><select id="ddlsub1" class="form-control input-sm" style="width:80%;">
                        </select>
                    </td>
                    <td style="width:40%;" align="center"><select  id="ddlbank1" class="form-control input-sm" style="width:80%;">
                        </select>
                    </td>
                   
              
                
                </tr>
              </table>



                      <table style="width: 100%" id="tblbutton">
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertcourse();" />
                    <input class="button" id="btnsubmit1" value="Submit" type="button" onclick="fnupdate();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" style="background-color:lightgrey; color:Black" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="Button2" value="Delete" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
              
               
       
<%--        =============================================================end add teacher=============================================================================================--%>  
     <table id="autocompleteTable" class="data-table" align="center" style="width: 80%;
            display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    <label>
                        Sr No</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Batchcode</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Standard</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Division</label>
                </td>
                <td style="width: 10%;">
                    <label>
                        Subject</label>
                </td>
                <td style="width: 20%;">
                    <label>
                        Teacher Name</label>
                </td>
                <td style="width: 5%;">
                    <label>
                        Update</label>
                </td>
                <%--<td style="width: 5%;">
                    delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
