<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="NocLetter.aspx.cs" Inherits="HR_NocLetter"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
           

            var student1 = "0";
            student1 = '<%=Session["student_for_NOC1"]%>';

            if (student1 != "0") {
                $('#txtstudent')[0].value = student1;                
                $('#abc').hide();
                $('#abcd').hide();               
                fngetStudentmoti1(student1);
                fngetdataforEntry();
                $('#btnsubmit').attr('disabled', 'disabled');
            }
            else {
                fngetbatchcode("1");
        /*        jAlert("put student code then press enter key.", "Information Message", function () {*/
                    $('#txtstudent').focus();
              //  });
            }
            var student = "0";
            student = '<%=Session["student_for_noc"]%>';

            if (student != "0") {

                //fnrecord(student);


            }
            $('#ddlbatch').focus();
            $('#ddlbatch').val("0");
            //fngetbatchcode("1");
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                  fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtstudent').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCode($('#txtstudent'), $('#ddlyear option:selected').val());
                        ///fnrecord($('#txtstudent'));
                    }
                }
            });

            //            $('#txtstudent').bind('keyup', function (e) {
            //                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
            //                    if ($('#txtstudent')[0].value.length >= 0) {
            //                        fngetStudentCode($('#txtstudent'));
            //                    }
            //                }
            //            });
            $('#txtstudent').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));




                        document.getElementById("ddlbatch").disabled = true;
                        document.getElementById("ddlclass").disabled = true;
                        document.getElementById("ddldivision").disabled = true;


                        // $("#ddlbatch").hide();// .disableSelection();
                    }
                }
            });


        });
        function fngetStudentmoti1(moticode1) {
            debugger;
            $.ajax({
                type: "POST",
                url: "NocLetter.aspx/Getstudentmoti",
                data: "{moticode:'" + moticode1 + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    var name = msg.d[0].Name;
                    $('#txtname').html(name);
                    $('#ddlbatch').children('option').remove();
                    $('#ddlbatch').append("<option>" + (msg.d[0].BatchCode) + "</option>");
                    $('#ddlclass').children('option').remove();
                    $('#ddlclass').append("<option>" + (msg.d[0].Caste) + "</option>");
                    $('#ddldivision').children('option').remove();
                    $('#ddldivision').append("<option>" + (msg.d[0].Division) + "</option>");
                },
            });
        }
        function fngetDivison(batchcode, class_name) {

            $.ajax({
                type: "POST",
                url: "NocLetter.aspx/fngetDivison",
                data: "{class_name:'" + class_name + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#ddldivision').empty();
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddldivision").append("<option value='" + (msg.d[i].Division) + "'>" + (msg.d[i].Division) + "</option>");
                    }
                   

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }

            });
        }
        function fnrecord(control) {
            deleteRow('autocompleteTable');
            debugger;
            $.ajax({
                type: "POST",
                url: "NocLetter.aspx/fnrecord",
                data: "{isCondition:24,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#autocompleteTable').show();
                    deleteRow('autocompleteTable');
                    addTableRow('#autocompleteTable', msg);
            







                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }

            });


        }
        //	function fngetBatchCodeOnKeyPress(control) 
        //	{
        //		if (control != "") 
        //		{
        //			$.ajax
        //			({
        //				type: "POST",
        //				url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
        //				data: "{BatchCode:'" + control + "'}",
        //				contentType: "application/json; charset=utf-8",
        //				dataType: "json",
        //				success: function(msg) 
        //				{
        //					$('#txtbatchno').autocomplete
        //					({
        //						source: msg.d,
        //						selectFirst: true,
        //						select: function(event, ui) {
        //							var loc_array = $('#txtbatchno')[0].value.split('|');
        //							$('#txtbatchno')[0].value = LTrim(RTrim(loc_array[0]));
        //							fngetStandard($('#txtbatchno')[0].value);
        //							return false;
        //						}
        //					});
        //				},
        //				error: function(msg) 
        //				{
        //					jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
        //						control.focus();
        //					});
        //					return;
        //				}
        //			});
        //		}
        //	}
        function fngetStudentCode(control, year) {
            debugger;



            if ($('#txtstudent')[0].value.toLowerCase() == "yyy" || $('#txtstudent')[0].value.toLowerCase() == "") {
                //             jAlert('Please enter valid date', 'Enter Valid Date', function (r) {

                //             });
                return;
            }


            $.ajax({
                type: "POST",
                url: "NocLetter.aspx/GetstudentCodeByBatch",
                // data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "',year:'" + year + "'}",
                data: "{surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    //                     $($('#txtstudent')).autocomplete
                    //                    ({
                    //                        source: msg.d,
                    //                        select: function (event, ui) {
                    //                            debugger;
                    //                            var loc_array = ui.item.value.split('|');
                    //                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                    //                            $('#txtstudent')[0].value = LTrim(RTrim(loc_array[5]));
                    //                            $('#ddlbatch').children('option').remove();
                    //                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                    //                            $('#ddlclass').children('option').remove();
                    //                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                    //                            $('#ddldivision').children('option').remove();
                    //                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
                    //                            return false;
                    //                        }
                    //          });
                    if (msg.d.length != null && msg.d.length != 0 && msg.d != "[]") {
                        debugger;
                        var name = JSON.parse(msg.d)[0].SurName + ' ' + JSON.parse(msg.d)[0].Name;
                        $('#txtname').html(name);
                        $('#ddldivision').empty();
                        $('#ddldivision').append("<option value='" + JSON.parse(msg.d)[0].Division + "'>" + JSON.parse(msg.d)[0].Division + "</option>");

                        $('#ddlclass').empty();
                        $('#ddlclass').append("<option value='" + JSON.parse(msg.d)[0].class_name + "'>" + JSON.parse(msg.d)[0].class_name + "</option>");

                        $('#ddlbatch').empty();
                        $('#ddlbatch').append("<option value='" + JSON.parse(msg.d)[0].batchCode + "'>" + JSON.parse(msg.d)[0].batchCode + "</option>");

                        fnrecord($('#txtstudent')[0].value);
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Please enter a valid student code.', 'Alert!!', function (r) {
                            $('#txtstudent').focus();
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

        function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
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
//        function fngetStudentCode(control) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetstudentCodeByBatched",
//                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    $(control).autocomplete
//				({
//				    source: msg.d,
//				    select: function (event, ui) {
//				        var loc_array = ui.item.value.split('|');
//				        $(control)[0].value = LTrim(RTrim(loc_array[0]));
//				        $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
//				        $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));
//				        $('#ddlclass')[0].value = LTrim(RTrim(loc_array[1]));
//				        $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
//				        $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[4]));
//				        return false;
//				    }
//				});
//                },
//                error: function (msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                    });
//                    return;
//                }
//            });
//        }
        function OnRadioClick(radio) {
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "000";

            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#ddlclass').val("0");
            $('#txtstudent')[0].value = "YYY";
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#autocompleteTable').hide();
            $('#ddldivision').val("0");
            $('#ddlbatch').val("0");
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            if (radio.value == "2") {
                $('#ddlbatch').focus();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                jAlert("put student code then press enter key.", "Information Message", function () {
                    $('#txtstudent').focus();
                });


            }
            else {
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
//                $('#ddlclass').get(0).options.length = 0
//                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            }
            $('#btnsubmit').prop('disabled', null);
        }
        function fngetdataforEntry() {
            $('#wait').show();
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            document.body.style.cursor = "wait";
            $.ajax({
                type: "POST",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',Std:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',Applicant:'" + $('#txtstudent')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "'}",
                url: "NocLetter.aspx/GetStudentDetailsBatchwise",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                deleteRow('autocompleteTable');
                                addTableRow('#autocompleteTable', msg);
                                //                                document.body.style.cursor = "default";
                                $('#wait').hide();
                            } else {

                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    //                                    document.body.style.cursor = "default";
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {

                    alert(msg.d);
                    document.body.style.cursor = "default";
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                    $('#wait').hide();

                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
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
                    for (var i = 0; i < n; i++) {
                        switch (i) {

                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += "<a href='#' onclick='fnCreateMarksheet1(" + msg.d[z].StudentCode + "," + msg.d[z].GRNumber + "" + ")' class='table-edits'></a>"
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
            debugger;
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
        function BindAcadmicYear() {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetAcadmicYear",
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
		                        $('#autocompleteTable').hide();
		                        deleteRow('autocompleteTable');
		                        $('#ddlbatch').focus();
		                    })

		                    for (var i = 0; i < msg.d.length; i++) {
		                        if (msg.d[i].Isselected) {
		                            //									$('#ddlyear').val(msg.d[i].ID);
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
        function fnCreateMarksheet1(studentCode, Noc_no) {
            debugger;
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax({
                type: "POST",
                url: "NocLetter.aspx/CreateMarksheet",
                data: "{StudentCode:'" + studentCode + "',noc_no:'" + Noc_no + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") 
                        {
                            
                            document.body.style.cursor = "default";
                            if (msg.d == "Success") {
                                jAlert(' File Created.', 'Information Message', function (r) {
//                                    $('#btndownload').prop('disabled', null);
//                                    $('#btndownload').focus();
                                    getExcelFile(0);

                                });
                            }
                            if (msg.d == "-2") {
                                jAlert('File Created.', 'Information Message', function (r) {
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus();

                                });
                            }
//                            else {
//                                jAlert('File Created..', 'Information Message', function (r) {
//                                    $('#btnsubmit').prop('disabled', null);
//                                    $('#btnsubmit').focus();
//                                });
//                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btndownload').prop('disabled', null);
                        $('#btndownload').focus();
                    });
                }
            });
        }
        function getExcelFile(FileId) {

            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            debugger; fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=NocLetter.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ClearForm() {
            $('#ddlclass').val("0");
            $('#ddlbatch').val("0");
            $('#ddldivision').val("0");
            $('#ddlbatch').focus();
            //            $('#autocompleteTable').hide();
            deleteRow('autocompleteTable');
        }
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Certificates >> No Objection Certificate </span>--%>
       <div class="header" style="padding-left: 0px;color:FloralWhite;">
                   <center id="abcd">
                   <a href="NocLetter.aspx">
                        <input type="radio" value="10" id="rbtmonth" class="inputRadio" checked="checked" name="menu" onclick="window.open('NocLetter.aspx','_self');" />&nbsp;&nbsp;NOC
                        &nbsp;&nbsp;</a>
                        <a href="NocReport.aspx">
                        <input type="radio" value="11" id="Radio1" class="inputRadio" name="menu" onclick="window.open('NocReport.aspx','_self');" />&nbsp;&nbsp;NOC REPORT
                        &nbsp;&nbsp;</a>
                    </center>
   
    </div>
   
    <div class="header" style="background-color:#D6E5F5;padding-left:0px;display:none;">
    <center id="abc">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;NEW NOC&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;DUPLICATE
        NOC</center>
    </div>

    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 426px">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 426px">
                    Section
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" class="form-control input-sm"  style="width: 140px;" name="D1" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2" style="color:Red">                 
                    Note: Enter the student code and press Enter. After the record is generated successfully, print the certificate on A4 size paper.
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 426px">
                    Standard&nbsp;
                </td>
                <td class="Label" colspan="4">
                    <select id="ddlclass" class="form-control input-sm" style="width: 140px;" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 426px">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="4">
                    <select id="ddldivision" class="form-control input-sm" style="width: 140px;" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 426px">
                    Student Code&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" class="form-control input-sm" onkeypress="fnDisableDD();" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 140px;"  />
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
        </table>
        
        <table style="width: 100%">
            <tr>
                <td colspan="2" align="center" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="getExcelFile(0);" style="display: none;" />
                   <%-- <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(this);" />--%>
                     <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input type="button" value="Exit" id="btnexit" class="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <br />
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr align="left">
                <td style="width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="center">
                    <b>Sr No</b>
                </td>
                 <td style="width: 10%;">
                   <b> Date</b>
                </td>
                <td style="width: 20%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                    <b>Student Code</b>
                </td>
                 <td style="width: 20%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                    <b>Name</b>
                </td>
               
                <td style="width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Roll No</b>
                </td>
                <td style="width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Standard-Div</b>
                </td>
               
                <td style="width: 15%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                   <b> Noc No.</b>
                </td>
                <td style="width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="center">
                   <b> Download</b>
                </td>
            </tr>
        </table>
    </div>

       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
