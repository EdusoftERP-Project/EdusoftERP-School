<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Rfid.aspx.cs" Inherits="Rfid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#ddlSubmit').prop("disabled", true);
            $('#txtfromacadmicyear').mask('9999', { placeholder: 'yyyy' });
            $('#txttoacadmicyear').mask('9999', { placeholder: 'yyyy' });


            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtcompanyname').focus();
            //fngetcompanycode("0");
            fnGetExistingDetails("0");
            $('#txttoacadmicyear').blur(function () {
                if ($('#txtfromacadmicyear')[0].value != "" && ($('#txtfromacadmicyear')[0].value).toUpperCase() != "YYYY") {
                    if ((parseInt(parseInt($('#txttoacadmicyear')[0].value) - parseInt($('#txtfromacadmicyear')[0].value)) > 1) || (parseInt(parseInt($('#txttoacadmicyear')[0].value) - parseInt($('#txtfromacadmicyear')[0].value)) < 1)) {
                        jAlert('Please enter proper academic year', 'Information Message', function () {
                            $('#txtfromacadmicyear').focus();
                        });
                        return;
                    }
                }
            });




            $('#txtfromacadmicyear').blur(function () {
                if ($('#txttoacadmicyear')[0].value != "" && ($('#txttoacadmicyear')[0].value).toUpperCase()
            != "YYYY") {
                    if ((parseInt(parseInt($('#txttoacadmicyear')[0].value) - parseInt($('#txtfromacadmicyear')[0].value)) > 1) || (parseInt(parseInt($('#txttoacadmicyear')[0].value) - parseInt($('#txtfromacadmicyear')[0].value)) < 1)) {
                        jAlert('Please enter proper academic year', 'Information Message', function () {
                            $('#txtfromacadmicyear').focus();
                        });
                        return;
                    }
                }
            });
            var Controlarr = new Array("#btnsubmit", "", "", "", "");
            fnAccessApply(Controlarr);
            $('#txtcode').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtcode')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtcode').focus();
                        });
                        return;
                    }
                }
            });
            debugger;
            $('#rbtexisting').bind("click", function () {

                if ($('input[name=radiobutton]:checked').val() == "2") {
                    fngetcompanycode("0");
                }
            });
        });

        function onblurCalculation() {

            var startyear = $("#txtfromacadmicyear")[0].value;
            var endyear = $("#txttoacadmicyear")[0].value;

            $("#txtstartdate")[0].value = "01/04/" + startyear;
            $("#txtenddate")[0].value = "31/03/" + endyear;

        }
        function OnRadioClick(ratio) {
            debugger;
            $('#ddlSubmit').prop("disabled", true);
            $('#hiddenCode')[0].value = "";
            $('#table1 input:text,textarea').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            deleteRow('autocompleteTable');
            if (ratio.value == "2") {
                $('#ddlSubmit').prop("disabled", false);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#table1').hide();
                $('#btnsubmit')[0].value = "Update";
                $('#autocompleteTable').show();
                fnGetExistingDetails("0");
            }
            else {
                $('#ddlSubmit').prop("disabled", false);
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#table1').show();
                $('#txtcode')[0].value = '000';
                $('#txtcode').attr('readonly', 'readonly');
                $('#autocompleteTable').hide();
                $('#txtcompanyname').focus();
                $('#txtcode').prop("disabled", true);
                $('#txtaddress').prop("disabled", true);
                $('#txtphone').prop("disabled", true);
                $('#txtfaxnumber').prop("disabled", true);
                $('#txtemailaddress').prop("disabled", true);
                $('#txtservicetaxno').prop("disabled", true);
                $('#txtrate').prop("disabled", true);
                $('#txtreceipt').prop("disabled", true);
                $('#txtphone').prop("disabled", true);
                $('#chkisselected').prop("checked", true);
                $('#txtstudentlink').prop("checked", true);
            }
        }
//        function fngetcompanycode(code) {
//            $.ajax
//		({
//		    type: "POST",
//		    url: "Rfid.aspx/getcompanyname",
//		    data: "{code:'" + code + "'}",
//		    contentType: "application/json",
//		    dataType: "json",
//		    success: function (msg) {
//		        if (msg.d.length > 0) {
//		            if (code == "0") {
//		                AssignvalueTextBoxess(msg.d[0]);
//		                $('#txtfromacadmicyear').focus();
//		                $('#txtcompanyname').prop("disabled", true);
//		                $('#txtcode').prop("disabled", true);
//		                $('#txtaddress').prop("disabled", true);
//		                $('#txtphone').prop("disabled", true);
//		                $('#txtfaxnumber').prop("disabled", true);
//		                //  $('#txtemailaddress').prop("disabled",true);
//		                $('#txtservicetaxno').prop("disabled", true);
//		                $('#txtrate').prop("disabled", true);
//		                $('#txtreceipt').prop("disabled", true);
//		                $('#txtphone').prop("disabled", true);
//		                $('#txtstudentlink').prop("disabled", true);
//		                return false;
//		            }
//		        }
//		    },
//		    error: function (msg) {
//		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//		        });
//		        return;
//		    }
//		});
//        }
        function fngetStudentCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetSchoolCode",
		    data: "{isCondition:1}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[0]));
				        $('#txtcode')[0].value = LTrim(RTrim(loc_array[1]));
				        $('#txtschoolname')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#txtschoolname').focus();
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
        function fninsertcompany() {
            var endDate = '2100';
            var startDate = '1945';
            if ($('#txtcompanyname')[0].value == "") {
                jAlert('Please enter schoool name', 'Information Message', function (r) {
                    $('#txtcompanyname').focus();
                });
                return;
            }
            if ($('#txtfromacadmicyear')[0].value == "" || $('#txtfromacadmicyear')[0].value < startDate) {
                jAlert('Please enter acadmic year', 'Information Message', function (r) {
                    $('#txtfromacadmicyear').focus();
                });
                return;
            }

            if ($('#txttoacadmicyear')[0].value == "" || $('#txttoacadmicyear')[0].value > endDate) {
                jAlert('Please enter acadmic year', 'Information Message', function (r) {
                    $('#txttoacadmicyear').focus();
                });
                return;
            }
            $('#btnsubmit').prop('disabled', 'disabled');
            var acdmicyear = $('#txtfromacadmicyear')[0].value + "-" + $('#txttoacadmicyear')[0].value;
            var ListDetails = [$('#txtcompanyname')[0].value,
		$('#txtaddress')[0].value,
		acdmicyear,
		$('#txtphone')[0].value,
		$('#txtfaxnumber')[0].value,
		$('#txtemailaddress')[0].value,
		$('#txtservicetaxno')[0].value,
		$('#txtrate')[0].value,
		$('#txtstudentlink')[0].value,
		$('#txtreceipt')[0].value,
		$('#txtcode')[0].value,
		$('input[name=radiobutton]:checked').val(),
		$('input[name=year]:checked').val(),
        $('#txtstartdate')[0].value,
        $('#txtenddate')[0].value,
          $('#txtpass')[0].value  //15
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Rfid.aspx/InsertupdateCompanyDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Acadmic year already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcompanyname').focus();
                                    });
                                }
                                else if (msg.d == "-4") {
                                    jAlert('&nbsp;&nbsp;&nbsp;&nbsp;Acadmic year details updated,\n&nbsp; System will restart automatically.', 'Information Message', function (r) {
                                        window.location = '../frmlogin.aspx';
                                    });
                                }
                                else if (msg.d == "-800") {
                                    jAlert('Lastest Acadmic Year For Student RFID Attendance Details Updated,\n&nbsp; System will restart automatically.', 'Information Message', function (r) {
                                        window.location = '../frmlogin.aspx';
                                    });
                                }
                                else if (msg.d == "800") {
                                    jAlert('Please Contact Administrator', 'Information Message', function (r) {
                                        window.location = '../frmlogin.aspx';
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Acadmic year details inserted..\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Acadmic Year Code:' + msg.d, 'Information Message', function (r) {
                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('Acadmic year details updated.', 'Information Message', function (r) {
                                                $('#txtcompanyname').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Acadmic year details  not updated.', 'Information Message', function (r) {
                                                $('#txtcompanyname').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Acadmic year details', 'Error Message', function (r) {
                                    $('#txtcompanyname').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Acadmic year details', 'Error Message', function (r) {
                                $('#txtcompanyname').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) { });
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
        function fnGetExistingDetails(code) {
            $.ajax
		({
		    type: "POST",
		    url: "Rfid.aspx/GetExistingCompanyDetails",
		    data: "{code:'" + code + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            if (code == "0") {
		                deleteRow('autocompleteTable');
		                $('#autocompleteTable').show();
		                addTableRow('#autocompleteTable', msg);
		                $('#autocompleteTable').show();
		            }
		            else {
		                deleteRow('autocompleteTable');
		                $('#autocompleteTable').hide();
		                AssignvalueTextBoxes(msg.d[0]);
		            }
		        }
		        else {
		            jAlert('Record not found', 'Information Message', function (r) { $('#txtcode').focus(); });
		        }
		    },
		    error: function () {
		        jAlert('Loading Error', 'Error Message', function (r) { });
		    }
		});
        }
        function PromptAlert(code) {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function (r) {
                if (r) {
                    fnDeleteAcadmicYear(code);
                }
            });
        }
        function fndelAcd(code) {
            PromptAlert(code);
        }
        function fnDeleteAcadmicYear(code) {
            $.ajax({
                type: "POST",
                url: "Rfid.aspx/DeleteAcadmicYear",
                data: "{code:'" + code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (msg.d == "150") {
                            jAlert('acadmic year not deleted', 'Information Message', function (r) {
                                $('#txtcode').focus();
                                fnGetExistingDetails("0");
                            });
                        }
                        else if (msg.d == "155") {
                            jAlert('Current acadmic year cannot be deleted', 'Information Message', function (r) {
                                fnGetExistingDetails("0");
                            });
                        }
                        else if (msg.d == "100") {
                            jAlert('acadmic year deleted', 'Information Message', function (r) {
                                fnGetExistingDetails("0");
                            });
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtcode').focus();
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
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
                                if (msg.d[z].Isrule == true)
                                    tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                else
                                    tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                if (msg.d[z].Isrule == true)
                                    tds += "<td style='width:20%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;
                            case 2:
                                if (msg.d[z].Isrule == true)
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:30%; 'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Isrule == true)
                                    tds += "<td style='width:10%;font-weight:bold; color:Navy' align='left'>";
                                else
                                    tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                                break;
                            //						   case 5: 
                            //								tds += "<td style='width:10%;' align='center'>"; 
                            //								var username = '<%= Session["UserName"] %>' 
                            //								var Access = '<%= Session["Access"] %>'; 
                            //								if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") && username.toLowerCase()=="admin") 
                            //									  tds += "<a href='#' onclick='fndelAcd("+ msg.d[z].ID+")' class='table-delete'></a>" 
                            //								else 
                            //									  tds += "<a href='#' class='table-delete'></a>" 
                            //								tds += "</td>"; 
                            //								break;                           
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
        function AssignvalueTextBoxes(item) {
            $('#table1').show();
            $('#hiddenCode')[0].value = item.ID;
            $('#txtcode')[0].value = item.ID;
            $('#txtcompanyname')[0].value = item.School;
            $('#txtaddress')[0].value = item.Address;
            var acdmicyear = item.Acadmicyear.split("-");
            $('#txttoacadmicyear')[0].value = acdmicyear[1];
            $('#txtfromacadmicyear')[0].value = acdmicyear[0];
            $('#txtphone')[0].value = item.Tele_No;
            $('#txtfaxnumber')[0].value = item.FaxData;
            $('#txtemailaddress')[0].value = item.Email;
            $('#txtservicetaxno')[0].value = item.ServiceTax;
            $('#txtrate')[0].value = item.Rate;
            $('#txtstudentlink')[0].value = item.StudentLink;
            $('#txtreceipt')[0].value = item.ReceiptNo;
            $('#chkisselected')[0].checked = item.Isselected;
            $('#txtstartdate')[0].value = item.AgencyName;
            $('#txtenddate')[0].value = item.BirthPlace;
            $('#txtpass')[0].value = item.Password;

        }
        function AssignvalueTextBoxess(item) {
            $('#txtcode')[0].value = item.ID;
            $('#txtcompanyname')[0].value = item.School;
            $('#txtaddress')[0].value = item.Address;
            $('#txtphone')[0].value = item.Tele_No;
            $('#txtfaxnumber')[0].value = item.Source;
            $('#txtemailaddress')[0].value = item.Email;
            $('#txtservicetaxno')[0].value = item.ServiceTax;
            $('#txtrate')[0].value = item.Rate;
            $('#txtstudentlink')[0].value = item.StudentLink;
            $('#txtreceipt')[0].value = item.Category;
            //$('#chkisselected')[0].checked=item.Isselected;
            $('#txtfromacadmicyear').focus();
        }  
    </script>

    <input id="hiddenCode" enableviewstate="true" type="hidden" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Master >> Academic Year </span>
    <div class="header" style="color:#20b2aa2e; font-family:Book Antiqua">
       <%-- <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;--%><input type="radio" value="2"
                id="rbtexisting" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style="color:#cd0a0abd; text-align:center"><b>Please Update Lastest Acadmic Year For Student RFID </b></span>  
    </div>   
    <div class="form">
        <table class="data-table"  id="table1" style=" display:none;font-family:Book Antiqua">
            <tr>
                <td class="col-sm-2" align="right" style="display:none">
                    Academic Year ID&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        readonly="readonly" style="width:300px; display:none" onkeydown="return Numericvalidation();" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" >
                    School Name&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtcompanyname" style="width:400px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                         />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Address&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <%--<textarea id="txtaddress" cols="0" rows="0" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="height: 30px; width: 90%;"></textarea>--%>
                    <input type="text" id="txtaddress" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width:400px;" height: 20px;" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                <div class="input-group">
                <span>
                          <input type="text" class="form-control input-sm"  id="txtfromacadmicyear" onfocus="DoFocus(this);" style="width:150px;" maxlength="4"  onblur="onblurCalculation(this);"/>
                 <span style="display:inline-block;">&nbsp;-&nbsp;<span style="display:inline-block;">
                   <input type="text" class="form-control input-sm"  id="txttoacadmicyear" onfocus="DoFocus(this);" style="width:150px;" maxlength="4"  onblur="onblurCalculation(this);" />
    </span></span></span>
         		</div>
                
                    <%--<input id="txtfromacadmicyear" onfocus="DoFocus(this);" style="width:100px;"  maxlength="4" onblur="DoBlur(this);"
                        class="form-control input-sm" />&nbsp;-&nbsp;
                    <input id="txttoacadmicyear" onfocus="DoFocus(this);" style="width:100px;"  maxlength="4" onblur="DoBlur(this);"
                        class="form-control input-sm" />--%>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" >
                    Telephone Number&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtphone" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:300px;" onkeydown="fnNumericvalidation(this);" class="form-control input-sm"  />
                </td>
            </tr>
            <tr style="display:none">
                <td class="col-sm-2" align="right">
                    Fax Number&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfaxnumber" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" >
                    E-mail ID&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtemailaddress" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);"  />
                </td>
            </tr>
              <tr style="display:none">
                <td class="col-sm-2" align="right" >
                   PASSWORD&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtpass" type="password"  onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" class="form-control input-sm" />
                       <input class="btn btn-success btn-sm" id="ddlSubmit" value="CHANGE PASSWORD" type="button"  onclick="window.location='../Master/OTPChangePassword.aspx'"   />
                </td>
            </tr>
            <tr  style="display:none">
                <td class="col-sm-2" align="right" >
                    GST No&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtservicetaxno" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
            <tr style="display:none">
                <td class="col-sm-2" align="right" >
                    Rate of %&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtrate" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" >
                    Website&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtstudentlink" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" >
                   School Registration Number&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    <input id="txtreceipt" onfocus="DoFocus(this);" style="width:300px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
                   <tr>
                <td class="col-sm-2" align="right">
                    Financial Year&nbsp;&nbsp;
                </td>
                <td>
                <div class="input-group">
                <span>
                         
  <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 150px"  onblur="onblurCalculation(this);"/>
                 <span style="display:inline-block;">&nbsp;-&nbsp;<span style="display:inline-block;">
  <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 150px"  onblur="onblurCalculation(this);"/>
    </span></span></span>
         		</div>
                
                  
                </td>
            </tr>

            <tr>
                <td class="col-sm-2" align="right" >
                    Is Selected Year&nbsp;&nbsp;
                </td>
                <td align="left">
                 <input type="checkbox" checked="checked" id="chkisselected" name="year" value="1"/>
                </td>
            </tr>
            <%--<tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertcompany();" />
                    
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="window.location='../Master/CompanyMaster.aspx'" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <%-- <div id="dvcompany" class="form">--%>
    <table id="autocompleteTable" class="table table-condensed table-bordered data-table" style="width: 100%; display: none; font-family:Book Antiqua">
        <tr>
            <td class="Label" style="width: 5%; color:Blue; font-weight:bold;" align="center">
                Sr No
            </td>
            <td class="Label" style="width: 20%; color:Blue; font-weight:bold;" align="left">
                School
            </td>
            <td class="Label" style="width: 30%; color:Blue; font-weight:bold;" align="left">
                Address
            </td>
            <td class="Label" style="width: 10%; color:Blue; font-weight:bold;" align="left">
                Academic Year
            </td>
            <td class="Label" style="width: 5%; color:Blue; font-weight:bold;" align="center">
                Update
            </td>
            <%--<td style="width: 10%;" align="center">
                Delete
            </td>--%>
        </tr>
    </table>
    <%--</div>--%>
</asp:Content>
