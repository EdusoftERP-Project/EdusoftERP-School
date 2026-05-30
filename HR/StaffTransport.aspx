<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffTransport.aspx.cs" Inherits="Master_StaffTransport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtsource').focus(); fnGetExistingsourceDetails();
        });
        function OnRadioClick(ratio) {
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            deleteRow('autocompleteTable');
            $('#table1').show();
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "00";
            });
            $('#txtsource')[0].value = "";
            fnGetExistingsourceDetails();
            $('#txtdestination')[0].value == "";
            $('#txtdistance')[0].value = "";
            $('#txtbusno')[0].value = "";
            $('#autocompleteTable').hide();
            $('#rbtnew').prop('checked', 'checked');
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#table1').hide();
                $('#autocompleteTable').show();
                fnGetExistingDetails("0");
                $('#btnsubmit')[0].value = "Update";
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#table1').show();
                $('#txtsource')[0].value = "";
                $('#txtdestination')[0].value == "";
                $('#autocompleteTable').hide();
                $('#txtlicenseno').focus();
                $('#txtdistance')[0].value = "";
                $('#txtbusno')[0].value = "";
            }
        }
        function fninsertbusdetails() {
            debugger;
            if ($('#txtsource')[0].value == "") {
                jAlert('Please Enter Source.', 'Information Message', function (r) {
                    $('#txtdrivername').focus();
                });
                return;
            }
            if ($('#txtdestination')[0].value == "") {
                jAlert('Please Enter Destination.', 'Information Message', function (r) {
                    $('#txthelpername').focus();
                });
                return;
            }
            if ($('#txtbusfee')[0].value == "") {
                jAlert('Please Enter Bus Fee', 'Information Message', function (r) {
                    $('#txtlicenseno').focus();
                });
                return;
            }
            var ListDetails = [
							$('#txtsource')[0].value,//0
							$('#txtdestination')[0].value,
							$('#txtbusfee')[0].value,//2
							$('input[name=radiobutton]:checked').val(),
							$('#hiddenid')[0].value,//4
                            $('#txtdistance')[0].value,
                            $('#txtbusno')[0].value//6
						  ];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
		({
		    type: "POST",
		    data: jsonText,
		    url: "StaffTransport.aspx/InsertupdateBusDetails",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "Error") {
		                switch (msg.d) {
		                    case "25":
		                        jAlert('Bus details not inserted.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#txtbusno').focus();
		                        });
		                        break;
		                    case "150":
		                        jAlert('Bus details already exists.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#txtbusno').focus();
		                        });
		                        break;
		                    case "100":
		                        jAlert('Bus details Inserted.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', 'disabled');

		                        });
		                        break;
		                    case "50":
		                        jAlert('Bus details updated.', 'Information Message', function (r) {
		                            fnGetExistingDetails("0");
		                        });
		                        break;
		                    case "10":
		                        jAlert('Bus details not updated.', 'Information Message', function (r) {
		                        });
		                        break;
		                    default:
		                        break;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting Bus Details', 'Error Message', function (r) {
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
        function fnGetExistingsourceDetails() {
            $.ajax
        ({
            type: "POST",
            url: "StaffTransport.aspx/GetExistingSourceDetails",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    $('#txtsource')[0].value = msg.d[0].Source;
                    $('#txtsource').prop('disabled', true);
                }
                else {
                    $('#txtsource')[0].value = "";
                    $('#txtsource').prop('disabled', false);
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { });
            }
        });
        }
        function fnGetExistingDetails(code) {
            debugger;
            $.ajax
        ({
            type: "POST",
            url: "StaffTransport.aspx/GetExistingBusDetails",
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
                        $('#table1').hide();
                    }
                    else {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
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
        function fndelAcd(code) {
            var username = '<%= Session["UserName"] %>'
            var Access = '<%= Session["Access"] %>';
            var alerts = "You don't Have Permission To Delete";
            if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") {
                jAlert('Do you want to delete this details:', 'Confirm Message', function (r) {
                    PromptAlert(code);
                });
            }
            else {
                jAlert(alerts, 'Information Message', function (r) {
                });
            }
        }
        function PromptAlert(code) {
            jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this details', 'Prompt for deletion', function (r) {
                if (r) {
                    fnDeleteAcadmicYear(code);
                }
            });
        }
        function fnDeleteAcadmicYear(code) {
            $.ajax({
                type: "POST",
                url: "StaffTransport.aspx/DeleteBusDetail",
                data: "{code:'" + code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (code == "0") {
                            jAlert('Bus details not deleted', 'Information Message', function (r) {
                                fnGetExistingDetails("0");
                            });
                        }
                        else {
                            jAlert('Bus details deleted', 'Information Message', function (r) {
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
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#table1').show();
            $('#hiddenid')[0].value = item.ID;
            if (parseInt(item.ID) == "1")
                $('#txtsource').prop('disabled', null);
            else
                $('#txtsource').prop('disabled', true);
            $('#txtbusfee')[0].value = item.Amount;
            $('#txtsource')[0].value = item.Source;
            $('#txtdestination')[0].value = item.Destination;
            $('#txtdistance')[0].value = item.Caste;
            $('#txtbusno')[0].value = item.City;
            //$('#txtdistance')[0].value = item.Distance;
            //$('#txtbusno')[0].value = item.Bus_No;
          
        }


        function addTableRow(jQtable, msg) {
            debugger;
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
                                tds += "<td style='width:15%;'align='left'>";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            
                            case 3:
                               // Distance
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].Caste;    // Distance
                                tds += "</td>";
                                break;
                            case 4:
                                //Bus_No
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].City;        //Bus_No
                                tds += "</td>";
                                break;
                            case 5:

                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].Amount + ".00";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                                break;

                            //                                case 5: 
                            //                                    tds += "<td style='width:5%;' align='center'>"; 
                            //                                    var username = '<%= Session["UserName"] %>' 
                            //                                    var Access = '<%= Session["Access"] %>'; 
                            //                                    if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") || username.toLowerCase()=="admin") 
                            //                                          tds += "<a href='#' onclick='fndelAcd("+msg.d[z].ID+")' class='table-delete'></a>" 
                            //                                    else 
                            //                                          tds += "<a href='#' class='table-delete'></a>" 
                            //                                            tds += "</td>"; 
                            //                                            break;                           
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
        
    </script>
    <input type="hidden" id="hiddenid" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       HR  >> Staff Transport</span>--%>
 <div class="header" style="background-color:#060613;color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
      
    </div>
    <div class="form">
        <table class="table table-striped table-condensed data-table" id="table1" style="width:100%">
            
            <tr>
               
            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:45%">
                    From School
                </td>
                <td>
                    <input id="txtsource" class="form-control input-sm" style="width:180px;" onKeyPress="return ValidateAlpha(event);" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:45%">
                  Destination
                </td>
                <td>
                    <input id="txtdestination"  class="form-control input-sm" style="width:180px;"  onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width:45%">
                  Distance KM
                </td>
                <td>
                    <input id="txtdistance"  class="form-control input-sm" style="width:180px;"onkeydown="return Numericvalidation();" <%--onKeyPress="return ValidateAlpha(event);"--%>/>
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width:45%">
                  Bus No
                </td>
                <td>
                    <input id="txtbusno"  class="form-control input-sm" style="width:180px;"onkeydown="return Numericvalidation();"  <%--onKeyPress="return ValidateAlpha(event);"--%>/>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:45%">
                  Amount
                </td>
                <td>
                    <input id="txtbusfee" style="width:180px;" onkeydown="return Numericvalidation();" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="btn btn-primary" id="btnsubmit" onclick="fninsertbusdetails()" />
                    <input type="reset" value="Clear" class="btn btn-primary" value="1" id="btnclear" onclick="OnRadioClick(this)" />
                    <input class="btn btn-primary" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    <b>Sr No.</b>
                </td>
                <td style="width: 15%;" align="center">
                   <b> Source</b>
                </td>
                <td style="width: 15%" align="center">
                    <b>Destination</b>
                </td>
                <td style="width: 15%" align="center">
                    <b>Distence Km</b>
                </td>
                 <td style="width: 15%" align="center">
                    <b>Bus No </b>
                </td>
                <td align="center" style="width: 10%;">
                   <b> Amount</b>
                </td>
                <td  style="width: 5%;" align="center">
                    <b>Update</b>
                </td>
                <%--<td style="width: 5%;">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>


