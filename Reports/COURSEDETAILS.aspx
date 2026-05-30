<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="COURSEDETAILS.aspx.cs" Inherits="Reports_COURSEDETAILS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Stduent's Syllabus Reports</span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
        <label id="addition" style="color: White;">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;Course Complete&nbsp;&nbsp;</label>
        <label id="updation" style="color: White;">
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this);" />&nbsp;&nbsp;Course Pending&nbsp;&nbsp;
        </label>
    </div>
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
                <select id="ddlbook" style="width: 140px;" class="form-control input-sm" onchange="getexitingdata();">
                    <option value="0">Select</option>
                </select>
            </td>
        </tr>
       
        <tr>
            <td colspan="4">
            </td>
        </tr>
    </table>
    <div>
    <table id="table2" class=" table table-condensed table-bordered table-hover table-responsive"
        style="width: 100%; margin: 0px auto">
        <tr>
            <td align="center" style="color:#2A11CB; font-weight:bold;">
                Sr No.
            </td>
            <td align="center" style="color:#2A11CB; font-weight:bold;">
                Module
            </td>
            <td align="center" style="color:#2A11CB; font-weight:bold;">
                Index
            </td>
        </tr>         
    </table>
    </div>
      <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
            <table style="width: 100%;">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                       <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                   
                    </td>
                    <td>
                         <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" /> 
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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            // getsubjectdetails();
        });
        //        function getsubjectdetails() {
        //            $.ajax({
        //                type: "POST",
        //                url: "COURSEDETAILS.aspx/  ",
        //                data: "",
        //                dataType: "json",
        //                contentType: "application/json;charset=utf-8",
        //                success: function (msg) {
        //                    alert('Success');
        //                },
        //                error: function (msg) {
        //                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

        //                    });
        //                    return;
        //                }
        //            })
        //        }
        function fngetbookdetails() {
            $.ajax({
                type: "POST",
                url: "COURSEDETAILS.aspx/getbookdetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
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
        function getexitingdata() {
            debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
            }
            var ListDetails = [
		   $('#ddlbatch option:selected').val(), //0
            //		   $('#txtteacher')[0].value, //1
		   $('#ddlclass option:selected').val(), //2
		   $('input[name=radiobutton]:checked').val(), //3
		   $('#ddldivision option:selected').text(), //4
			$('#ddlbook option:selected').val(), //5
           $('input:radio[name=radiobutton]:checked').val() //6    
            ]
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "COURSEDETAILS.aspx/getdetails",
                data: jsonText,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "") {
                        if (msg.d.length > 0) {
                            debugger;
                            //                            $('#table2').find("tr:gt(0)").remove();
                            //                            $.each(msg.d, function (index, item) {
                            //                                $('#table2').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'> <input type='checkbox' id='subject'/>" + (item.BookName).toUpperCase() +
                            //                        "</td><td align='center'><input type='checkbox' id='subject'/>"
                            //                        + (item.Name).toUpperCase() + "</td><td align='center'><input type='checkbox' id='subject'/>" 
                            //                        + (item.Name1).toUpperCase() + "</td></tr>");
                            //                                //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                            //                            });
                            //                        }
                            $('#table2').show();
                            addTableRow('#table2', msg)
                            $('#table2').show();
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
                    if (((count) % 2) == 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                if (z == 0) {
                                    var Id = msg.d[z].AccountId;
                                    
                                   
                                        tds += "<td align='center'> ";
                                   
                                    //                                    tds += "<td align='center'> <input type='checkbox' id='moduleID' onclick='CheckBoxFunction(" + Id + ")' />";
                                    tds += msg.d[z].Name;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    var Id = msg.d[z].AccountId;
                                        tds += "<td align='center'>";
                                    tds += msg.d[z].Name;
                                }
                                else {
                                    tds += "<td align='center'>";
                                }
                                tds += "</td>";
                                break;
                            case 2:
                                if (z == 0) {
                                    var Id = msg.d[z].ColContactNo;
                                    var Indexname = msg.d[z].Name1;
                                   
                                 
                                        tds += "<td align='center'>";
                                   
                                    tds += msg.d[z].Name1;
                                }
                                else if (msg.d[z].Name1 != msg.d[z - 1].Name1) {
                                    var Id = msg.d[z].ColContactNo;
                                    if (msg.d[z].Name1 != "" && msg.d[z].Name1 != null) {
                                        
                                     
                                            tds += "<td align='center'>";
                                       
                                        tds += msg.d[z].Name1;

                                    }
                                    else {
                                        tds += "<td align='center'>";
                                    }

                                }
                                else {
                                    tds += "<td align='center'>";
                                }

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
        function CheckBoxFunction(Id) {
            debugger;
            if ($('#moduleID').is(':checked') == true) {
                $.ajax({
                    type: "POST",
                    url: "COURSEDETAILS.aspx/checkmodule",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: "{ModuleId:'" + Id + "',subjectname:'" + $('#ddlbook option:selected')[0].value + "',value:'" + $('input:radio[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                    success: function (msg) {
                        deleteRow('table2');
                        $('#table2').show();
                        addTableRow('#table2', msg)
                        $('#table2').show();
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
            else {
                if ($('#moduleID').is(':checked') == false)
                    $.ajax({
                        type: "POST",
                        url: "COURSEDETAILS.aspx/checkmodule",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        data: "{ModuleId:'" + Id + "',subjectname:'" + $('#ddlbook option:selected')[0].value + "',value:'" + $('input:radio[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                        success: function (msg) {
                            deleteRow('table2');
                            $('#table2').show();
                            addTableRow('#table2', msg)
                            $('#table2').show();
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            });
                            return;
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
        function CheckBoxIndexFunction(Id) {
            debugger;
            if ($('#IndexID').is(':checked') == true) {
                $.ajax({
                    type: "POST",
                    url: "COURSEDETAILS.aspx/checkIndex",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: "{IndexId:'" + Id + "',subjectname:'" + $('#ddlbook option:selected')[0].value + "',value:'" + $('input:radio[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                    success: function (msg) {
                        deleteRow('table2');
                        $('#table2').show();
                        addTableRow('#table2', msg)
                        $('#table2').show();
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
            else {
                if ($('#IndexID').is(':checked') == false)
                    $.ajax({
                        type: "POST",
                        url: "COURSEDETAILS.aspx/checkIndex",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        data: "{IndexId:'" + Id + "',subjectname:'" + $('#ddlbook option:selected')[0].value + "',value:'" + $('input:radio[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                        success: function (msg) {
                            deleteRow('table2');
                            $('#table2').show();
                            addTableRow('#table2', msg)
                            $('#table2').show();
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
            }
        }
        function OnRadioClick(radio) {
            if (radio.value == 1) {
                $('#table1').show();
                $('#table2').show();
            }
            else {
                $('#table1').show();
                $('#table2').show();
                $('#btnsubmit').hide();
            }
        }
        function ClearForm() {

            deleteRow('table2');
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#ddlbook').val("0");
            $('#ddlbatch').focus();
            $('#rbtnew').prop('checked', 'checked');
        }

    </script>
</asp:Content>

