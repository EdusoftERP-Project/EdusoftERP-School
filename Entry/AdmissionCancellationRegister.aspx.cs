<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TeacherSubjectsEntry.aspx.cs" Inherits="Entry_TeacherSubjectsEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            var Controlarr = new Array("#btnsubmit", "", "");
            fnAccessApply(Controlarr);
            var array;
            //            setInterval("location.reload();", 5000);
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    GetSubject();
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
                deleteRow('autocompleteTable');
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
        function fnGetExistingDetails(CLASS_ID) {
            debugger;
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (CLASS_ID == "0") {
                            $('#table2').hide();
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#btnsubmit').hide();
                        }
                        else {
                            $('#table2').hide();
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
        function Update(CLASS_ID) {
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/GetExistingBatchDetails",
                data: "{CLASS_ID:'" + CLASS_ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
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
        function AssignvalueTextBoxes(item) {
        debugger;
            $('#hiddenteacherCode')[0].value = item.ID;
            $('#hiddenteacherid')[0].value = item.RollNumber1;
            $('#ddlbatch')[0].value = item.BatchCode;
            $('#txtteacher')[0].value = item.SurName;
            if ($('#ddlbatch option:selected').text() != "Select") {
                fngetStd($('#ddlbatch')[0].value, item.strClass);
            }
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (item.strClass) + "</option>");
            //            GetSubject();

            //            $('#ddlsubjectCode')[0].value = item.strClass1;
            //            $('#ddlsubjectCode').val(item.strClass1);
            GetSubject(item.strClass1);

            $('#ddlsubjectCode').val(item.strClass1);

            $('#ddldivision').children('option').remove();
            $("#ddldivision").append("<option value='" + item.Division + "'>" + (item.Division) + "</option>");
            $('#hiddenSubjectCode')[0].value = item.strClass1;
            fnenternewkeyword(item.Division);
            //            fngetSubjectCode($('#ddlsubjectCode'));
            $('#table1').show();
            $('#table2').hide();
            $('#btnsubmit').show();
        }
        function fngetTeacherNameOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "TeacherSubjectsEntry.aspx/GetTeacherNameOnKeyEnter",
                    data: "{TeacherName:'" + $('#txtteacher')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete
					({
					    source: msg.d,
					    selectFirst: true,
					    select: function (event, ui) {
					        var loc_array = $('#txtteacher')[0].value.split('|');
					        $('#txtteacher')[0].value = LTrim(RTrim(loc_array[1]));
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
            if ($('#ddlsubjectCode').val() == "0") {
                jAlert('Please select subject', 'Information Message', function (r) {
                    $('#ddlsubjectCode').focus();
                });
                return;
            }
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
            if ($('#txtteacher')[0].value == "") {
                jAlert('Please enter teacher name', 'Information Message', function (r) {
                    $('#txtteacher').focus();
                });
                return;
            }
            var ListDetails = [
		   $('#ddlbatch option:selected').val(),
		   $('#txtteacher')[0].value,
		   $('#ddlclass option:selected').val(), //2
		   $('input[name=radiobutton]:checked').val(),
		   $('#ddldivision option:selected').text(),
			$('#ddlsubjectCode option:selected').val(), //5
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

                                    });
                                    break;
                                case "50":
                                    jAlert('Record updated.', 'Information Message', function (r) {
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
            $('#txtteacher')[0].value = "";
            $('#ddlbatch').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
            $('#txtteacher')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                //                $('#btnsubmit')[0].value = "Update";
                $('#table2').show();
                $('#table1').hide();
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#btnsubmit').hide();
                $('#ddlbatch').focus();
                $.ajax({
                    type: "POST",
                    url: "TeacherSubjectsEntry.aspx/getdetails",
                    contentType: "application/json;charset=utf-8",
                    data: "{}",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#dbatchcode').empty().append('<option selected value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $('#dbatchcode').append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    },
                    error: function () {
                    }
                });
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#table2').hide();
                $('#ddlbatch').val("0");
                $("#autocompleteTable").hide();
                $('#table1').show();
                $('#btnsubmit').show();
                $('#ddlbatch').focus();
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
        function addTableRow(jQtable, msg) {
            deleteRow('autocompleteTable');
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
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchFor;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
                                break;
                            //					   case 5:               
                            //                            tds += "<td style='width:5%;' align='center'>";               
                            //                            var username = '<%= Session["UserName"] %>'               
                            //                            var Access = '<%= Session["Access"] %>';               
                            //                            if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") || username.toLowerCase()=="admin")               
                            //                                  tds += "<a href='#' onclick='PromptAlert("+msg.d[z].ID+")' class='table-delete'></a>"               
                            //                            else               
                            //                                  tds += "<a href='#' class='table-delete'></a>"               
                            //                                    tds += "</td>";               
                            //                                    break;               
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
                                fnGetExistingDetails("0");
                            });
                        }
                        else {
                            jAlert('Record deleted', 'Information Message', function (r) {
                                fnGetExistingDetails("0");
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

        function getdiv() {
            debugger;
            $.ajax({
                type: "POST",
                url: "TeacherSubjectsEntry.aspx/getdivision",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatchcode option:selected').val() + "',Class:'" + $('#dclass option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddivision').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#ddivision').append("<option>" + (msg.d[i].Division).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }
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
                            $('#autocompleteTable').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#autocompleteTable').show();
                                $('#autocompleteTable').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.BatchCode + "</td><td align='center'>" + item.Classname + "</td><td align='center'>" + item.Division + "</td><td align='center'>" + item.Subject + "</td><td align='center'>" + item.Name + "</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=updatedetails('" + encodeURI(item.BatchCode) + "','" + item.Classname + "','" + item.Division + "','" + encodeURI(item.Subject) + "','" + encodeURI(item.Name) + "');>Edit</button></td></tr>");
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

        function updatedetails(BatchCode, Classname, Division, Subject, Name) {
            debugger;
            $('#rbtnew').attr('checked', null);
            $('#rbtexisting').prop('checked', 'checked');
            $('#table2').hide();
            $('#autocompleteTable').hide();
            $('#table1').show();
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

    </script>
    <input type="hidden" id="hiddenteacherid" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <input type="hidden" id="hiddenteacherCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         ENTRY >> TEACHER SUBJECT FOR SCHOOL TIME TABLE </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION</label>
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
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section &nbsp;
                </td>
                <td>
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Standard&nbsp;
                </td>
                <td>
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Division&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Name of Teacher&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtteacher" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px"
                        class="form-control input-sm" />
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
            <tr id="trsecondaryexam">
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlsubjectCode" style="width: 145px;" class="form-control input-sm">
                    </select>
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 60%; display: none;" id="table2">
            <tr>
                <td class="text-right">
                    <label for="dbatchcode">
                        Section</label>&nbsp;&nbsp;
                </td>
                <td>
                    <select id="dbatchcode" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getcls(this)">
                    </select>
                </td>
                <td class="text-right">
                    <label for="dclass">
                        Class</label>&nbsp;&nbsp;
                </td>
                <td>
                    <select id="dclass" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getdiv(this)">
                    </select>
                </td>
                <td class="text-right">
                    <label for="ddivision">
                        Division</label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddivision" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getttteacher(this)">
                    </select>
                </td>
            </tr>
        </table>
        <table style="width: 100%" id="tblbutton">
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" style="background-color:lightgrey; color:Black" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="Button2" value="Delete" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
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
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
