<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="HouseEntry.aspx.cs" Inherits="Entry_HouseEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            fngethouse();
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

            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");
                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });
            $('#ddldivision').bind('change', function ()
             {               
            });
        });
        function funmoticall() {
        deleteRow('autocompleteTable');
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select Standard', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            document.body.style.cursor = "wait";
            $('#btnsubmit').attr('disabled', 'disabled');
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "HouseEntry.aspx/GetStudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',IsUpdate: '" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            debugger;
                            if (msg.d.length > 0) {
                                debugger;
                                $('#Homes').show();
                                $('#autocompleteTable').show();
                                deleteRow('autocompleteTable');
                                addTableRow('#autocompleteTable', msg);
                                $('#btnsubmit').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg);
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                    $('#wait').hide();
                }
            });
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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenCode_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddenEmail_" + count + "' value='" + msg.d[z].FormNumber + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].FormNumber;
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
        function addmobile(tableID, isCheck) {
            debugger;
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "", Eml = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenCode_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                        }
                    }
                }
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var Emlid = "#hiddenEmail_" + array[1];
                            var Emailid = $(Emlid)[0].value;
                            if (Eml == "")
                                Eml = Emailid;
                            else {
                                if (Emailid != "0")
                                    Eml = Eml + "," + Emailid;
                            }
                        }
                    }
                }
                if (phn == "" || phn == "0") {
                    jAlert('Please select student', 'Information Message', function (r) {
                    });
                }
                else if ($('#ddlhouse option:selected').text().toUpperCase() == "SELECT") {
                jAlert('Please select New House', 'Information Message', function (r) {
                    $('#ddlhouse').focus();
                });
                }
                else {
                    $('#wait').show();
                    $.ajax({
                        type: "POST",
                        url: "HouseEntry.aspx/InsertStudentTransferDetails",
                        data: "{Code:'" + phn + "',Form:'" + Eml + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Divisions:'" + $('#ddlmotidiv option:selected').text() + "',HouseName:'" + $('#ddlhouse option:selected').text() + "',HouseID:'" + $('#ddlhouse option:selected').val() + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != "" && msg.d != "null") {
                                if (msg.d == "100") {
                                    jAlert('Student successfully Added to selected House', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', true);
                                        $('#btndownload').prop('disabled', null);
                                        $('#Button1').prop('disabled', null);
                                        $('#wait').hide();                                        
                                        window.location.reload();
                                    });
                                }
                                else {
                                    jAlert('Student not Add to selected House', 'Information Message', function (r) {
                                        $('#wait').hide();                                       
                                        window.location.reload();
                                    });
                                }
                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }
        function fngethouse()
        {
            debugger;
            $.ajax
            ({
                type: "post",
                url: "HouseEntry.aspx/GethouseName",
                data: "{HouseName:'" + $('#ddlhouse option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlhouse').get(0).options.length = 0
                        $('#ddlhouse').get(0).options[0] = new Option("SELECT", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlhouse').get(0).options[$('#ddlhouse').get(0).options.length] = new Option(item.HCW, item.ID);
                        });
                        $('#ddlhouse').focus();
                    }
                    else {
                        jAlert('Please create House Master first', 'Information Message', function (r) {
                            $('#wait').hide();
                            $('#ddlhouse').focus();
                        });
                    }
                }

            })
        }
        function ClearForm() {
            $('#ddlclass').val("0");
            $('#ddlbatch').val("0");
            $('#ddldivision').val("0");           
            deleteRow('autocompleteTable');
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').prop('disabled', true);
            $('#Button1').prop('disabled', true);
        }

        
      
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Entries >> House Entry </span>
        <div class="header" style="background-color: #LIGHTSEAGREEN; color: FloralWhite;">
        </div>
    <div class="header" style="background-color: #060613; color: FloralWhite;display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;VIEW
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section
                </td>
                <td style="width: 15%">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">SELECT</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 15%;">
                    Standard
                </td>
                <td class="Label" align="left" style="width: 35%;">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">SELECT</option>
                    </select>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right">
                    Division
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">SELECT</option>
                    </select>
                </td>
            </tr>
            
            <tr>
                <td align="center" colspan="4">
                <input class="button" id="btnGetStud"  value="Get Students" type="button" onclick="funmoticall();"/>                    
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%; font-family:Book Antiqua;
            display: none;">
            <tr align="center" style="color:Blue;">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 10%;" align="left">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%;" align="left">
                    <b>Student Name</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Standard Div</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Roll No</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Form No</b>
                </td>               
            </tr>
        </table>
        <table class="data-table" style="width: 100%; font-family:Book Antiqua"  id="Homes" >
        <tr>
            <td class="Label" align="left">
                    House Name &emsp;
                    <select id="ddlhouse" style="width: 150px;">
                        <option value="0">SELECT</option>
                    </select>    &emsp; &emsp;           
                    <input class="button" id="btnsubmit" disabled="disabled" value="Add In House" type="button" onclick="addmobile('autocompleteTable',1);" />
                 </td>   
            </tr>
            </table>
    </div>
    
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
