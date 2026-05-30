<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OnlineAdmissionEntry.aspx.cs" Inherits="OnlineAdmission_OnlineAdmissionEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
<link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
<script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
<%--==================================================================JavaScript======================================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
        GetCategory();
    });


    function GetCategory() {
        $.ajax
            ({
                type: "POST",
                url: "OnlineAdmissionEntry.aspx/GetCategory",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#ddlCategory").append("<option>" + obj.Category + "</option>");
                    });
                },
                error: function (msg) {
                }
            });
    }

    function GetStudent() {
        debugger;
        $('#wait').show();
        deleteRow('autocompleteTable');
        $.ajax
            ({
                type: "POST",
                url: "OnlineAdmissionEntry.aspx/GetStudents",
                data: "{Type:'" + $("input[name='Chknewupdate']:checked").val() + "',Category:'" + $("#ddlCategory option:selected").val() + "',Class:'" + $("#ddlClass option:selected").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        addTableRow('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured Load', 'Information Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
    }


    function addTableRow(jQtable, msg) {
        $('#btnaddmobile').css('display', 'inline');
        $('#btnaddemail').css('display', 'inline');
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
                            debugger;
                            tds += "<td style='width:5%;'align='center'>";
                            if ($("input[name='Chknewupdate']:checked").val() == 0) {
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                            }
                            else {
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' checked='checked' /> ";
                            }
                            tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].FatherMail + "' enableviewstate='true' />"
                            tds += "<input type='hidden' id='hiddencode_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:14%;' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].Category;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='center' >OA";
                            tds += msg.d[z].StudentCode;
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

    function CheckAll() {
        if ($("#checkAll").is(":checked") == true) {
            $(".checkbox1").attr("checked", true);
        }
        else {
            $(".checkbox1").attr("checked", false);
        }
    }


    function addemail(tableID, isCheck) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var email = "";
            var scode = "";
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var array = chkbox.id.split("_");
                        var eid = "#hiddeemail_" + array[1];
                        var codeid = "#hiddencode_" + array[1];

                        var eno = $(eid)[0].value;
                        var code = $(codeid)[0].value;
                        if (eno.length > 5) {
                            if (email == "") {
                                email = eno;
                                scode = code;
                            }
                            else {
                                email = email + "," + eno;
                                scode = scode + "," + code;
                            }
                        }
                    }
                }
            }
            email = LTrim(RTrim(email));
            if (email == "" || email == "0") {
                jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "OnlineAdmissionEntry.aspx/addTOSession",
                    data: "{data:'" + email + "',code:'" + scode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d[0] == "100") {
                            jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else
                            fnGetMailPage();
                        //window.open("../EMAIL/Send_MAIL.aspx");

                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) {
                        });
                    }
                });
                //replace text
                // CheckCellValue(tableID);
            }

        } catch (e) {
            alert(e);
        }
    }

    function fnGetMailPage() {
        myfunction($("#myfancymail"));
    }
    function myfunction(me) {
        // $(me)[0].click();
        $(me).fancybox({
            'autoScale': false,
            'width': '1000',
            'transitionIn': 'elastic',
            'transitionOut': 'elastic',
            'speedIn': 500,
            'speedOut': 300,
            'autoDimensions': true,
            'centerOnScroll': true // remove the trailing comma!!
        }).click();
    }



    function addSave(tableID, isCheck) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var email = "";
            var scode = "";
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var array = chkbox.id.split("_");
                        var eid = "#hiddeemail_" + array[1];
                        var codeid = "#hiddencode_" + array[1];

                        var eno = $(eid)[0].value;
                        var code = $(codeid)[0].value;
                        if (eno.length > 5) {
                            if (email == "") {
                                email = eno;
                                scode = code;
                            }
                            else {
                                email = email + "," + eno;
                                scode = scode + "," + code;
                            }
                        }
                    }
                }
            }
            email = LTrim(RTrim(email));
            if (email == "" || email == "0") {
                jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "OnlineAdmissionEntry.aspx/Save",
                    data: "{data:'" + email + "',code:'" + scode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if ($("input[name='Chknewupdate']:checked").val() == 0) {
                            jAlert("Admission Details Added Successfuuly", "Success Message", function (r) {
                            });
                        }
                        else {
                            jAlert("Admission Details Updated Successfuuly", "Success Message", function (r) {
                            });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) {
                        });
                    }
                });
            }

        } catch (e) {
            alert(e);
        }
    }


</script>

<%--==================================================================HTML============================================================================--%>
   
   <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;" href="../EMAIL/SingleMailWithData.aspx"></a>
   
   <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Admin >> Admission Entry</span>
    
      <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="0" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="1"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
    </div>

    <div class="form">
        <table id="table1" style="width: 60%;" class="data-table">
        <tr>
        <td>Select Category</td>
            <td>
                <select class="form-control input-sm" id='ddlCategory'>
                    <option value="YYY">YYY</option>
                </select>
            </td>
        </tr>
        <tr>
        <td>Select Class</td>
            <td>
                <select class="form-control input-sm" id='ddlClass' onchange="GetStudent();" style="width:150px;">
                    <option value="0">--Select--</option>
                    <option value="11">11</option>
                    <option value="12">12</option>
                    <option value="13">13</option>
                    <option value="14">14</option>
                    <option value="15">15</option>
                </select>
            </td>
        </tr>
        </table>

        <table id="autocompleteTable" style="width: 80%;" class="data-table">
        <tr style="font-weight:bold;color:Blue;text-align:center;">
        <td><input id="checkAll" type="checkbox" onchange="CheckAll();" /></td>
        <td>Student Name</td>
        <td>Category</td>
        <td>Application ID</td>
        </tr>
        </table>


           <br/><br/>
           <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;z-index: 9;">
            <table style="width: 100%;">
                <tr align="center">
                    <td>
                        <input class="button" id="btnaddemail" value="SEND E-MAIL"
                            type="button" onclick="addemail('autocompleteTable',1);" />
                    
                        <input class="button" id="Button1" value="SAVE"
                            type="button" onclick="addSave('autocompleteTable',1);" />

                        <input class="button" id="Button2" value="CLEAR" type="button" onclick="window.location.reload();" />
                    </td>
                </tr>
            </table>
        </div>



    </div>
    
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; width: 2px; vertical-align: middle; height: 5px;font-family: Verdana; color: #000000; position: absolute; top: 45%; left: 40%;
            right: 40%; margin-left: -88px; font-size: small; background-color: #3C8DBC"
            id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif" width="400" height="200" alt="Processing" />
        </div>
    </div>


</asp:Content>

