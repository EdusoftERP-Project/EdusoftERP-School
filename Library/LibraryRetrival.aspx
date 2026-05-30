<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LibraryRetrival.aspx.cs" Inherits="Library_LibraryRetrival" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
<script src="../Javascript/json2.js" type="text/javascript"></script>
<script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
<script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
<script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
<script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

<%--===============================================================JavaScript==========================================================================--%>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {

        $('#autotable').hide();
        $('#wait').hide();
        fnGetStatus();
        fnGetCategory();

        $('#txtaccession').bind('keydown', function (r) {
            fnGetAccession();
        });


        $('#txtrack').bind('keydown', function (r) {
            fnGetRackNo();
        });

        $('#txttitle').bind('keydown', function (e) {
            fnGetTitle();
        });
        $('#txtStudent').bind('keydown', function (e) {
            fnGetStudent();
        });
        $('#txtStaff').bind('keydown', function (e) {
            fnGetStaff();
        });
    });

    function fnGetAccession() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{AccessionNo:'" + $('#txtaccession')[0].value + "'}",
            url: "LibraryRetrival.aspx/BookDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtaccession').autocomplete({
                    source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txtaccession')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }

                });
            },
            error: function (msg) {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }

    function fnGetRackNo() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{RackNo:'" + $('#txtrack')[0].value + "'}",
            url: "LibraryRetrival.aspx/RackNo",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtrack').autocomplete({
                    source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txtrack')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }

                });
            },
            error: function (msg) {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }


    function fnGetStatus(){
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "LibraryRetrival.aspx/GetStatus",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlstatus").append("<option value='" + obj.status + "'>" + obj.status + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }


    function fnGetCategory() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "LibraryRetrival.aspx/GetCategory",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlcategory").append("<option value='" + obj.Category_Name + "'>" + obj.Category_Name + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }


    function fnGetTitle() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{Title:'" + $('#txttitle')[0].value + "'}",
            url: "LibraryRetrival.aspx/GetTitle",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txttitle').autocomplete({
                    source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txttitle')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });

            },
            error: function () {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (e) {
                });
                return;
            }
        });
    }

    function fnGetStudent() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{Title:'" + $('#txtStudent')[0].value + "'}",
            url: "LibraryRetrival.aspx/GetStudent",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtStudent').autocomplete({
                    source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txtStudent')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });

            },
            error: function () {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (e) {
                });
                return;
            }
        });
    }
    function fnGetStaff() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{Title:'" + $('#txtStaff')[0].value + "'}",
            url: "LibraryRetrival.aspx/GetStaff",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtStaff').autocomplete({
                    source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txtStaff')[0].value = LTrim(RTrim(loc_array[1]));
                        return false;
                    }
                });

            },
            error: function () {
                jAlert('Error Discription :' + msg.d, 'Error Message', function (e) {
                });
                return;
            }
        });
    }
    function fnGetindexdetails() {
        debugger;
        deleteRow('autotable');
        $('#wait').show();
        $.ajax({
            type: "POST",
            url: "LibraryRetrival.aspx/Getsearchdetails",
            data: "{AccessionNo:'" + $('#txtaccession')[0].value + "',RackNo:'" + $('#txtrack')[0].value + "',Category:'" + $('#ddlcategory option:selected').val() + "',Status:'" + $('#ddlstatus option:selected').val() + "',title:'" + $('#txttitle')[0].value + "',StudentCode:'" + $('#txtStudent')[0].value + "',Staff:'" + $('#txtStaff')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#wait').hide();
                if (msg.d.length > 0) {
                    addTableRow('#autotable', msg);
                    $('#autotable').show();                  
                }
                else {
                    jAlert('Record not found.', 'Information Message', function (r) {
                    });
                }
                },
                error:function(msg)
                {
                    jAlert('Record not found.Please Try Again', 'Information Message', function (r) {

                    });
                }
        });
    }

    //Create table for existing index data
    function addTableRow(jQtable, msg) {
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var Board = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((Board) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += msg.d[z].Board;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Address;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].BankName;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Applicant;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += msg.d[z].Status;
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%;'align='center' >";
                            tds += msg.d[z].Author;
                            tds += "</td>";
                            break;
                        case 7:
                            if (msg.d[z].StudentCode == "ISSUED")
                                tds += "<td style='width:2%;color:RED;' align='center' >";
                            else
                                tds += "<td style='width:2%;'align='center' >";

                            tds += msg.d[z].StudentCode;
                            tds += "</td>";


                            if (msg.d[z].AccountType == "Not Assigned")
                                tds += "<td style='width:2%;color:red;' align='center' >";
                            else
                                tds += "<td style='width:2%;'align='center' >";

                            tds += msg.d[z].AccountType;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='center' >";
                            //tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" + msg.d[z].Board + ");'>View</a></font>";
                            tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' id='" + msg.d[z].Board + "' onclick='ShowmodaldialogueBox(this);'>View</a></font>";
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

    function ShowmodaldialogueBox(control) {
        debugger;
        var id = control.id;
        //alert(id);
        window.open('LibraryRetrivalDetails.aspx?AccessionNo=' + id);
        //GetDetails();
    }
   

//    function getDetails() {
//        debugger;
//        window.location = 'LibraryRetrivalDetails.aspx?AccessionNo=' + $("#txtaccession")[0].value + '';
//    }

</script>

<%--===============================================================HTML==========================================================================--%>

<input type="hidden" id="hiddenId" enableviewstate="true" value="0" />
<input type="hidden" value="Library" class="pageHead" />
<div>
<%--<span id="SpanTitle" style="color:Maroon; font-family:Book Antiqua; font-size:medium;">Library >> Library Retrival</span>--%><br />
<table id="table" class="table table-bordered" style="width:90%; font-family:Book Antiqua;" align="center"> 
<tr>
<td align="right">
ACCESSION NO :
</td>
<td>
<input type="text" id="txtaccession" class="form-control input-sm"/>
</td>
<td align="right">
BOOK STATUS :
</td>
<td>
<%--<input type="text" id="txtstatus" class="form-control input-sm"/>--%>
<select id='ddlstatus' class="form-control input-sm">
<option value="">YYY</option>
</select>
</td>
</tr>

<tr>
<td align="right">
RACK NO :
</td>
<td>
<input type="text" id="txtrack" class="form-control input-sm"/>
</td>
<td align="right">
BOOK CATEGORY :
</td>
<td>
<%--<input type="text" id="txtcategory" class="form-control input-sm"/>--%>
<select id='ddlcategory' class="form-control input-sm">
<option value="">YYY</option>
</select>
</td>
</tr>

<tr>
<td align="right">
BOOK TITLE :
</td>
<td colspan="3">
<input type="text" id="txttitle" class="form-control input-sm"/>
</td>
    </tr>
    <tr>
    <td align="right">
STUDENT CODE :
</td>
<td>
<input type="text" id="txtStudent" class="form-control input-sm"/>
</td>
     <td align="right">
STAFF :
</td>
<td>
<input type="text" id="txtStaff" class="form-control input-sm"/>
</td>
</tr>

<tr>
<td colspan="4" align="center">
<input type="button" id="btnSearch" value="Search" class="btn btn-primary" onclick="fnGetindexdetails();"  />
<input type="button" id="btnclear" value="Clear" class="btn btn-warning" onclick="window.location.reload();"  />
<input type="button" id="btnexit" value="Exit" class="btn btn-danger" onclick=""  />

</td>
</tr>
</table>

<table id="autotable" class="table table-bordered" style="width:90%; font-family:Book Antiqua;" align="center"> 
<tr style="color:Blue;">
<td align="center">ACCESSION NO</td>
<td align="center">RACK NO</td>
<td align="center">BOOK TYPE</td>
<td align="center">BOOK CATEGORY</td>
<td align="center">BOOK TITLE</td>
<td align="center">BOOK STATUS</td>
<td align="center">AUTHOR NAME</td>
<td align="center">AVAILABILITY</td>
<td align="center">TYPE</td>
<td align="center">VIEW</td>
</tr>
</table>
<div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>

</div>

</asp:Content>

