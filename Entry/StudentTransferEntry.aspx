<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentTransferEntry.aspx.cs" Inherits="Entry_StudentTransferEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            //		$('#txtreceiptno').bind('keydown', function(e) 
            //		{
            //			if($('#txtreceiptno')[0].value!="")
            //			{
            //			    var key = e.which;
            //                if (key == 13) 
            //                {
            //                    e.preventDefault();
            //				    fngetdataOnStudentCodeEnter($('#txtapplicant'));  
            //				}
            //			}
            //		}); 
            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length == 10) {
                        var key = e.which;
                        if (key == 13) {
                            fnGetStudentRef();
                        }
                    }
                    else if ($('#txtapplicant')[0].value.length >= 1 && $('#txtapplicant')[0].value.length < 6) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }

            });
            function fnGetStudentRef() {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "StudentTransferEntry.aspx/GetStudentCodeFromRef",
                    data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-10") {
                            jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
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


            $('#txtapplicant').focus();
        });
        function fnenternewkeyword(Division) {
            if ($('#ddlclass option:selected')[0].text != "Select") {
                fngetDivison1($('#txtbatchno')[0].value, $('#ddlclass option:selected')[0].text, Division);
                // $("#ddldivision")[0].value=Division;

            }
        }
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[5]));
				        fngetdataOnStudentCodeEnter();
				        return false;
				    }
				});
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetDivison1(batch, standard, Division) {

            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {

                        $('#ddldivision').children('option').remove();
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        for (var i = 0; i < msg.d.length; i++)
                            $("#ddldivision").append("<option value='" + (msg.d[i].Division) + "'>" + (msg.d[i].Division) + "</option>");

                        //                        $('#ddldivision').val(selectval);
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


        function fngetdataOnStudentCodeEnter() {
            $.ajax({
                type: "POST",
                data: "{Applicant:'" + $('#txtapplicant')[0].value + "',Radio:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "StudentTransferEntry.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtapplicant')[0].value = msg.d[0].StudentCode;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                $('#ddldivision1').children('option').remove();
                                $("#ddldivision1").append("<option>" + (msg.d[0].Division) + "</option>");
                                $("#ddldivision1").attr('disabled', 'disabled');
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                                    $('#ddldivision').children('option').remove();
                                    // $("#ddldivision").append("<option>" + (msg.d[0].strClass1) + "</option>");
                                    fnenternewkeyword(msg.d[0].strClass1);
                                    //                                document.getElementById("ddldivision").value=msg.d[0].strClass1;
                                }
                                else {
                                    fnenternewkeyword("0");
                                }

                                $('#txtapplicant').focus();
                            }
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
        function fninsertFormadmission() {
            if ($('#ddldivision option:selected')[0].text == "Select") {
                jAlert('Please Select Division', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }
            $('#btnsubmit').attr('disabled', 'disabled');

            var ListDetails = [$('#txtapplicant')[0].value,
					 $('#txtbatchno')[0].value,
					 $('#ddlclass option:selected').text(), //2
					 $('#txtrollnumber')[0].value,
					 $('#txtgrnumber')[0].value,
					 $('#txtreceiptno')[0].value, //5
					 $('#ddldivision option:selected').text(),
					 $('input[name="Chknewupdate"]:checked').val(), //7
					 $('#txtdate')[0].value,
					 $('#txtreceiptno')[0].value, //9
					 $('#ddldivision1 option:selected').text(),
					 ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentTransferEntry.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Form number already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', null);
                                        $('#txtformnumber').focus();
                                    });
                                }
                                else if (msg.d == "-4") {
                                    jAlert('Max number of student admitted into selected Section.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', null);
                                        $('#txtbatchno').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=Chknewupdate]:checked').val()) {
                                        case "1":
                                            jAlert('Student transfer details Inserted', 'Information Message', function (r) {
                                                $('#txtreceiptno')[0].value = msg.d;
                                                $('#btnview').attr('disabled', null);
                                                $('#btnview').focus();
                                                $('#btnsubmit').attr('disabled', 'disabled');
                                            });
                                            break;
                                        case "2":
                                            jAlert('Student transfer details updated.', 'Information Message', function (r) {
                                                $('#btnview').attr('disabled', null);
                                                $('#btnview').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Student transfer details  not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                    $('#txtreceiptno').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting student transfer details', 'Error Message', function (r) {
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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {

                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function OnRadioClick(ratio) {
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#txtreceiptno')[0].value = '000';
            $('#ddldivision').val("0");
            $('#ddldivision1').get(0).options[0] = new Option("Select", "0");
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtdate')[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#btnDelete').attr('disabled', null);
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                //			$('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnDelete').attr('disabled', 'disabled');
                $('#txtreceiptno').focus();
            }
        }
        function AssignvalueTextBoxesReceiptDetails(msg) {
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txtfathername')[0].value = msg.d[0].FatherName;

            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");

        }
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 ENTRY >> STUDENT DIVISION TRANSFER </span>
    <div class="header" style="color: FloralWhite; padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;UPDATE
            </center>
    </div>
    <div>
        <table id="table2" class="data-table">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;
                </td>
                <td style="height: 5px; width: 138px;">
                    <input id="txtdate" class="form-control input-sm" style="width: 145px;" />
                </td>

                   <td align="right" class="col-sm-2" style="width: 25%">
                  <span>Receipt No <span style="display:inline-block;">
          
                    <input id="txtreceiptno" style="width: 145px;" disabled="disabled" class="form-control input-sm"
                        value="000" /></span></span>
                </td>

                  <td align="left" colspan="2" rowspan="1">
                    <div  style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <%--<span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>--%>
              <span style="font-size:medium;color:Green;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>  <span style="color:Red; font-size:medium;"> in Applicant Textbox </span></div>
              
                </td>


            </tr>
            <tr align="left">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;
                </td>
                <td style="width: 138px">

                    <input id="txtapplicant" style="width: 145px;" class="form-control input-sm" />
                </td>
                <td style="width: 262px" align="right">
                   <span>SurName <span style="display:inline-block;">
                    <input id="txtsurname" style="width: 145px; " disabled="disabled"
                        class="form-control input-sm" /></span></span>
                </td>
                <td style="width: 262px" align="right">
                                   <span>Student Name <span style="display:inline-block;">
                    <input id="txtname" style="width: 145px; " disabled="disabled"
                        class="form-control input-sm" /></span></span>
                </td>
                <td align="right" style="width: 262px">
                    <span>Father Name <span style="display:inline-block;">
                    <input id="txtfathername" class="form-control input-sm" style="width: 145px;
                       " disabled="disabled" /></span></span>
                </td>
            </tr>
<%--            <tr>
            <td>
            </td>
                <td style="width: 262px" align="right">
                    SurName
                </td>
                <td style="width: 262px" align="right">
                    Student Name
                </td>
                <td style="width: 262px" align="center">
                    Father Name
                </td>
            </tr>
            <tr>--%>

              <td class="col-sm-2" align="right" style="width: 15%">
                    Section&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" style="width: 145px;" class="form-control input-sm" disabled="disabled"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 15%">
                   <span>  Standard&nbsp;&nbsp;<span style="display: inline-block;">

                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                    </span></span>
                </td>
                <td style="width: 262px" align="right">
                    <span>Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" style="width: 145px;" class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
                <td style="width: 262px" align="right">
                    <span>GR No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtgrnumber" class="form-control input-sm" disabled="disabled" style="
                            width: 145px;" /></span></span>
                </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Current Division&nbsp;
                </td>
                <td>
                    <select id="ddldivision1" style="width: 145px; " class="form-control input-sm" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="width: 262px;" align="right">
                    <span style=" color:Red;">New Division&nbsp;&nbsp;<span style="display: inline-block;">
                        <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </span></span>
                </td>
            </tr>
            <%-- 
           
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Old Division&nbsp;
                </td>
                <td class="Label" align="left" style="width: 138px">
                    <select id="ddldivision1" style="width: 150px; height: 20px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 262px">
                    New Division&nbsp;
                    <select id="ddldivision" style="width: 150px; height: 20px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>--%>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnDelete" style="display: none;" value="Delete" type="button"
                        onclick="DeleteReceipt();" disabled="disabled" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
