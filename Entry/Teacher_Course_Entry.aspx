<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Teacher_Course_Entry.aspx.cs" Inherits="Entry_Teacher_Course_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="hiddenbookid" enableviewstate="true" />
    <input type="hidden" id="hiddenteacherid" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        ENTRY >> STUDENT SYLLABUS COMPLETE ENTRY </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
        <label id="addition" style="color: White;">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio"
                name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;</label>
        <label id="updation" style="color: White;">
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION&nbsp;&nbsp;
        </label>
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right">
                    <label>
                        Section&nbsp;&nbsp;
                    </label>
                </td>
                <td>
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    <label>
                        Standard&nbsp;&nbsp;
                    </label>
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <label>
                        Division&nbsp;&nbsp;
                    </label>
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm" onchange="fngetbookdetails();">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="height: 5px;" align="right" colspan="1">
                    <label>
                        Book Name:
                    </label>
                </td>
                <td align="left">
                    <select id="ddlbook" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 33px">
                    <label>
                        Name of Teacher&nbsp;&nbsp;
                    </label>
                </td>
                <td style="height: 33px">
                    <input id="txtteacher" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px"
                        class="form-control input-sm" />
                </td>
                <td style="height: 5px;" align="right" colspan="1">
                    <label id="date">
                        Date&nbsp;&nbsp;
                    </label>
                </td>
                <td align="left">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText form-control"
                        style="width: 140px" />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="updatebtn" value="Submit" type="button" onclick="getexitingdata();" style="display:none;"/>
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(1);" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="Button1" value="Exit" type="button"style="background-color:lightgrey" onclick="window.location='../Home/HomeDashboard'" />
                    
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table width="100%" id="table2" class="data-table" style="display:none;">
            <tr>
            <td align="center" style="width:5%;">
            Sr.No
            </td>
            <td align="center">
            Teacher Name
            </td>
            <td align="center">
            Date
            </td>
            <td align="center">
            Subject
            </td>
            <td align="center">
            
            </td>
            </tr>
        </table>
    </div>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //  table1
            $('#table1').show();
//            getexitingdata();
            $('#table2').hide();

            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    fngetbookdetails($('#ddlbatch option:selected').val(), $('#ddlclass option:selected').text());
                }
            });
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $('#ddlbook').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#ddlbook')[0].value != "")
                        debugger;
                    $('#txtteacher').focus();
                }
            });
            // fngetbookdetails($('#ddlbatch option:selected').val(), $('#ddlclass option:selected').text());
            $('#txtteacher').bind('keydown', function (e) {
                debugger;
                if ($('#txtteacher')[0].value != "") {
                    if ($('#txtteacher')[0].value.length >= 1) {
                        //					if ($('input[name=radiobutton]:checked').val() == "1") 
                        //					{
                        fngetTeacherNameOnKeyPress($('#txtteacher'));
                        //					}
                    }
                }
            });

        });
        function fngetbookdetails() {
            $.ajax({
                type: "POST",
                url: "Teacher_Course_Entry.aspx/getbookdetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbook').children('option').remove();
                        $("#ddlbook").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            debugger;
                            $("#ddlbook").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                            //                            $('#bookid')[0].value = msg.d[i].ID;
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
        function fngetTeacherNameOnKeyPress(control) {
            debugger;
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "Teacher_Course_Entry.aspx/GetTeacherNameOnKeyEnter",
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
        function fngetdata() {
            debugger;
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
		   $('#ddlbatch option:selected').val(),//0
		   $('#txtteacher')[0].value,//1
		   $('#ddlclass option:selected').val(), //2
		   $('input[name=radiobutton]:checked').val(),//3
		   $('#ddldivision option:selected').text(),//4
			$('#ddlbook option:selected').val(), //5
			$('#hiddenteacherid')[0].value, //6          
         $('#txtstartdate')[0].value, //7
         $('#hiddenbookid')[0].value, //8
         $('#hiddenID')[0].value
		]
            $('#btnsubmit').attr('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "Teacher_Course_Entry.aspx/InsertupdateTeacherSubjectDetails",
                data: jsonText,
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
        var radiovalue = "";
        function OnRadioClick(radio) {
            debugger;
            $('#table2').hide();
            $('#table1').show();
            $('#txtteacher')[0].value = "";
            deleteRow('table2');
            $('#btnsubmit').prop('disabled', null);
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
//            $('#ddlclass').get(0).options.length = 0
//            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
//            $('#ddldivision').get(0).options.length = 0
//            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
//            $('#ddlbook').get(0).options.length = 0
//            $('#ddlbook').get(0).options[0] = new Option("Select", "0");
            if (radio.value == "2") {
                debugger;
                $('#table1').hide();
                getexitingdata();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#table1').show();
                $('#table2').show();
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#ddlbatch').bind('change', function () {
                    if ($(this).val() != "0") {
                        fngetStandard($('#ddlbatch option:selected').text());
                    }
                });
                $('#ddlclass').bind("change", function () {
                    if ($(this).val() != "0") {
                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    }
                });                
           
                radiovalue = radio.value;
                $('#ddlbatch').focus();
                $('#txtstartdate').hide();
                $('#date').hide();
                $('#btnsubmit').hide();
                $('#updatebtn').show();
                deleteRow('table2');          
            }
            else {
               // $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);               
                $('#ddlbatch').val("0");
                $("#autocompleteTable").hide();
                $('#table1').show();
                $('#table2').hide();
              //  $('#btnsubmit').show();
                $('#ddlbatch').focus();
                deleteRow('table2');
            }
        }
        function getexitingdata() {
        debugger;
         if ($('#ddlbatch option:selected').val() == "0") {
             jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });                
            }
         var ListDetails = [
		   $('#ddlbatch option:selected').val(),//0
		   $('#txtteacher')[0].value,//1
		   $('#ddlclass option:selected').val(), //2
		   $('input[name=radiobutton]:checked').val(),//3
		   $('#ddldivision option:selected').text(),//4
			$('#ddlbook option:selected').val(), //5
			$('#hiddenteacherid')[0].value //6    
            ]
         var jsonText = JSON.stringify({ ilist: ListDetails });
         $.ajax({
             type: "POST",
             url: "Teacher_Course_Entry.aspx/getdetails",
             data: jsonText,
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg != "") {
                     if (msg.d.length > 0) {
                         debugger;
                         //$('#table2').find("tr:gt(0)").remove();
                         $('#table1').hide();
                         $.each(msg.d, function (index, item) {
                             
                             $('#table2').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>"
                        + (item.Name).toUpperCase() + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + item.BookName + "</td><td align='center'><button type='button' class='btn btn-primary' onclick='fnGetExistingDetails(" + item.ID + ");'>Edit</button></td></tr>");
                             //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                         });
                     }
                 }
             },
             error: function () {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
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
     function fnGetExistingDetails(code) {
         debugger;
         $('#hiddenID')[0].value = code;
         $.ajax({
             type: "POST",
             url: "Teacher_Course_Entry.aspx/getdetailsforupdate",
             data: "{code:" + code + "}",
             dataType: "json",
             contentType: "application/json;charset=utf-8",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     $('#table1').show();
                     deleteRow('table2');
                     $('#table2').hide();
                     $('#date').show();
                     $('#txtstartdate').show();
                     $('#hiddenbookid')[0].value = msg.d[0].Day;
                     $('#hiddenteacherid')[0].value = msg.d[0].NO;
                     $("#ddlbatch option:contains(" + msg.d[0].BatchCode + ")").attr('selected', 'selected');
                     //                     $('#ddlbatch option:selected').text() = msg.d[0].BatchCode;
                     $("#ddlclass option:contains(" + msg.d[0].Classname + ")").attr('selected', 'selected');
                     //                     $('#ddlclass option:selected').text() = msg.d[0].Classname;
                     //                     $("#ddldivision option:contains(" + msg.d[0].Division + ")").attr('selected', 'selected');
                     //                     //                     $('#ddldivision option:selected').text() = msg.d[0].Division;
                     //                     $("#ddlbook option:contains(" + msg.d[0].BookName + ")").attr('selected', 'selected');
                     //                     $('#ddlbook option:selected').text() = msg.d[0].BookName;
                  //-- $("#ddldivision option:selected")[0].remove();
                     $("#ddldivision").append('<option style="color:black;">' + msg.d[0].Division + '</option>');
                  //---$("#ddlbook option:selected")[0].remove();
                     $("#ddlbook").append('<option style="color:black;">' + msg.d[0].BookName + '</option>');
                     $('#txtteacher')[0].value = msg.d[0].Name;
                     $('#txtstartdate')[0].value = msg.d[0].Date;
                     $('#btnsubmit').show();
                     $('#updatebtn').hide();
                     $('#btnsubmit')[0].value = "Update";
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }
         });
     
     }
    </script>
</asp:Content>
