<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryConfirmation.aspx.cs" Inherits="ENQUIRY_EnquiryConfirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#wait').hide();

        $("#txtStartDate")[0].value = fngetDate();


        $("#txtEndDate")[0].value = fngetDate();

        // 1. Initialize datepicker WITHOUT the mask plugin
        $("#txtStartDate").datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            maxDate: null,
            onSelect: function (selectedDate) {
                $("#txtStartDate").datepicker("option", "minDate", selectedDate);
            }
        });
        $("#txtEndDate").datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            maxDate: null,
            onSelect: function (selectedDate) {
                $("#txtEndDate").datepicker("option", "minDate", selectedDate);
            }
        });

        // 2. Auto-format typed input — strips slashes, adds them back on the fly
        $("#txtStartDate").on("input", function () {
            var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
            var formatted = "";

            if (val.length >= 1) formatted = val.substring(0, 2);
            if (val.length >= 3) formatted += "/" + val.substring(2, 4);
            if (val.length >= 5) formatted += "/" + val.substring(4, 8);

            $(this).val(formatted);
        });
        $("#txtEndDate").on("input", function () {
            var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
            var formatted = "";

            if (val.length >= 1) formatted = val.substring(0, 2);
            if (val.length >= 3) formatted += "/" + val.substring(2, 4);
            if (val.length >= 5) formatted += "/" + val.substring(4, 8);

            $(this).val(formatted);
        });

        // 3. On blur, validate and correct any partial/invalid dates
        $("#txtStartDate").on("blur", function () {
            var val = $(this).val();
            if (val === "" || val === "dd/mm/yyyy") return;

            var parts = val.split("/");
            if (parts.length === 3 && parts[2].length === 4) {
                try {
                    // Try parsing — this triggers datepicker's built-in validation
                    $.datepicker.parseDate("dd/mm/yy", val);
                } catch (e) {
                    $(this).val(""); // Clear if invalid date
                }
            }
        });
        $("#txtEndDate").on("blur", function () {
            var val = $(this).val();
            if (val === "" || val === "dd/mm/yyyy") return;

            var parts = val.split("/");
            if (parts.length === 3 && parts[2].length === 4) {
                try {
                    // Try parsing — this triggers datepicker's built-in validation
                    $.datepicker.parseDate("dd/mm/yy", val);
                } catch (e) {
                    $(this).val(""); // Clear if invalid date
                }
            }
        });

    });


    

    function fnGetExistingdetails() {
        debugger;
        deleteRow('autocompleteTable');
        $('#wait').show();
        $.ajax({
            type: "post",
            url: "EnquiryConfirmation.aspx/GetExistingDetails",
            data: "{startdate:'" + $('#txtStartDate')[0].value + "',enddate:'" + $('#txtEndDate')[0].value + "',Name:'" + $('#txtname')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#wait').hide();
                        } else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    }
                }

            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();
                $('#wait').hide();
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



    function OnRadioClick() {
        $('#txtStartDate')[0].value = "";
        $('#txtEndDate')[0].value = "";
        $('#autocompleteTable')[0].value = "";


    }


    function addTableRow(jQtable, msg) {
        debugger;
        $('#wait').show();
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
                    debugger;

                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].Enqid;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].EnqDate;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].EnyStuName;
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].Gender;
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].Stdand;
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].StuDob;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:2%;' align='left'>";
                            tds += msg.d[z].StuAge;
                            tds += "</td>";
                            break;

                        case 8:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].ParentName;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;

                        case 10:
                            tds += "<td style='width:30%;' align='left'>";
                            tds += msg.d[z].StuAddress;
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:30%;' align='left'>";
                            tds += msg.d[z].StuComment;
                            tds += "</td>";
                            break;

                        case 12:
                            tds += "<td style='width:5%;' align='left'>";
                            //   tds += msg.d[z].Confirm;
                            if (msg.d[z].Confirm == "1") {
                                tds += "<input type='checkbox'  class='checkbox1' checked='checked' name='checkbox'  id='chk_" + msg.d[z].Enqid + "' value='' /> ";
                            }
                            else {
                                tds += "<input type='checkbox'  class='checkbox1' name='checkbox'  id='chk_" + msg.d[z].Enqid + "' value='' /> ";
                            }
                            tds += "</td>";
                            break;

                        case 13:
                            tds += "<td style='width:5%;' align='left'>";
                            // tds += msg.d[z].Confirm;
                            //   tds += "<a href='#'  onclick='fnclick(" + msg.d[z].Enqid + ")' style='color:red;' class=''><b>Submit</b>&emsp;<span ></span></a>"
                            tds += "<a name='button' href='#' id='buttonsubmit' value='Save' class='btn btn-success' onclick='insertupdateremark(" + msg.d[z].Enqid + ")'>Submit</a>";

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



    function clearrecords() {
        debugger;
                $('#txtStartDate')[0].value = "";
                $('#txtEndDate')[0].value = "";
        deleteRow('autocompleteTable');
    }    

    function insertupdateremark(code) {
        debugger;
        $('#wait').show();
        var confirm = "";

        if ($("#chk_" + code).prop('checked') == true) {
            confirm = "1";
        }
        else{
            //confirm = "0";
            jAlert("Please Select Enquiry Confirmation To Admission", "Alert", function (r) {
                $('#wait').hide();
            });
        }
        $.ajax({
            type: "POST",
            data: "{Enq_id:'" + code + "', Confirm: '" + confirm + "'}",
            url: "EnquiryConfirmation.aspx/insertremark",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d[0] === "moti") {
                    jAlert("Something is missing", "Alert", function (r) {
                        $('#wait').hide();
                    });
                }
                else
                {                    
                    jAlert("Record Inserted", "Information Message", function (r) {
                        //location.reload();
                        deleteRow('autocompleteTable');
                        fnGetExistingdetails();
                        $('#wait').hide();
                    });
                }

            },
            error: function (msg) {
                jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    $('#wait').hide();
                });
            }
        });
    }



    function insertupdateremark1(code) {
        debugger;

        var table = document.getElementById('autocompleteTable');

        var count = table.rows.length

      
        var result = "";
        var rows = $('#autocompleteTable tr:gt(0)');



        rows.each(function (index) {
            debugger;
            var pro = "", intrest = "", improvement = "";
            $(this).children("td").each(function () {
                debugger;
                if (this.childNodes.length > 0) {
                    debugger;
                    //select-one For DropDown && text for textbox
                    if (this.childNodes[0].type == "text") {
                        debugger;
                        //alert(this.childNodes[0].value);

//                        if (this.childNodes[0].name == "checkbox") {
//                            pro = this.childNodes[0].value;
//                            if (pro == "0") {
//                                jAlert('Please Select pro', 'Warning Message', function (r) {
//                                    this.childNodes[0].focus();
//                                });
//                                return;
//                            }
//                        }
                        
                        debugger;
                        if (code != "") {
                            debugger;

                            $.ajax({
                                type: "POST",
                                data: "{Enq_id:'" + code + "',Confirm:'" + code + "'}",
                                url: "EnquiryConfirmation.aspx/insertremark",
                                contentType: "application/json;charset=utf-8",
                                dataType: "json",
                                success: function (msg) {
                                    debugger;
                                   
                                    jAlert("Record Inserted", "Information Message", function (r) {
                                    });
                                    code = "";
                                    intrest = "";
                                    improvement = "";
                                },
                                error: function (msg) {
                                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                                    });
                                }
                            });
                        }
                    }
                }
            });
        });
    }




</script>
<%-- <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Enquiry >> Enquiry Confirmation To Admission</span> --%>
    
    
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center" border="0">
             <tr>
              <td style="vertical-align: middle; text-align: right; width: 15% ;">
             From Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:15%;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>

              <td style="vertical-align: middle; text-align: right; width:15% ;">
             To Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:15%;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtEndDate" placeholder="DD/MM/YYYY" />
              </td>
             <%--</tr>
             <tr>--%>
              <td style="vertical-align: middle; text-align: right; width: 15% ;">
             Student Name :
            </td>
            <td style="vertical-align: middle; text-align: right; width:15%;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtname"
                   />
              </td>
             </tr>
              <tr>
                        <td colspan="6" align="center">
                       <%--<input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fnGetExistingdetails();" />--%>
                       <%-- <input class="btn btn-primary" id="Button2" value="Clear" type="button" onclick="location.reload();" />--%><%--clearrecords();--%>                    
                      <%-- <input class="btn btn-info" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                             <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGetExistingdetails();" />
                             <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.Reload();" />
                            <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                       </td>
                
                
                </tr>
         </table>
         <table style="width: 100%; display:none;" class="table table-bordered" id="autocompleteTable" align="center" border="0">
        <thead>
            <tr>
                <td style=" font-weight:bold; color:Blue;">
                    Sr.No
                </td>
                <td style=" font-weight:bold; color:Blue;">
                   Enq_ID
                </td>
                <td style=" font-weight:bold; color:Blue;">
                   Date
                </td>
                <td style=" font-weight:bold; color:Blue;">
                    Student Name
                </td>
                   <td style=" font-weight:bold; color:Blue;">
                    Gender
                </td>
                <td style=" font-weight:bold; color:Blue;">
                 Class/Standard
                </td>
                <td style=" font-weight:bold; color:Blue;">
                   DateofBirth
                </td>
                 <td style=" font-weight:bold; color:Blue;">
                  Age
                </td>

                 <td style=" font-weight:bold; color:Blue;">
                   Parent Name
                </td>
                 <td style=" font-weight:bold; color:Blue;">
                 Contact No
                </td >
                  <td style=" font-weight:bold; color:Blue;">
                Address
                  </td>
                <td style=" font-weight:bold; color:Blue;">
                 Comment
                </td>
                <td style=" font-weight:bold; color:Blue;">
                 Admission Confirm
                </td>
                <td style=" font-weight:bold; color:Blue;">
                 Confirm
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
   
     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>


</asp:Content>

