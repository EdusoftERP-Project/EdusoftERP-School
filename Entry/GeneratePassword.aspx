<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GeneratePassword.aspx.cs" 
Inherits="Home_GeneratePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <%--<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />--%>
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>
   <%-- <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />  --%>  
  
<%--=============================================================================JavaScript==========================================================--%>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        fngetbatchcode("3");
        //            $('#ddlbatch').bind("change", function () {
        //                if ($(this).val() != "0") {
        //                 
        //                    fngetBatchCodeOnKeyPress($('#ddlbatch'));
        //                }
        //            });

        $('#txtstudent').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    fngetStudentCodeOnEnter($('#txtstudent'));
                    $('#btnsubmit').focus();
                }
            }
        });

        $('#txtstudent').bind('keydown', function (e) {
            debugger;
            if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                if ($('#ddlbatch option:selected').val() != "0") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                       // $('#btnsubmit').focus();
                    }
                }
            }
        });

        $('#btnsubmit').focus();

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

        $('#ddlbatch').bind('keyup', function (e) {
            debugger;
            if ($('#ddlbatch')[0].value != "") {
                if ($('#ddlbatch')[0].value.length >= 1) {
                    //fngetBatchCodeOnKeyPress($('#ddlbatch'));
                }
            }
        });
    });

        function fngetBatchCodeOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $("#hiddenBatchID")[0].value = LTrim(RTrim(loc_array[6]));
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

        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
//                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                $('#txtstudent')[0].value = msg.d[0].StudentCode;
                                
                               //  $("#ddldivision")[0].value = msg.d[0].Division;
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

        function fngetStudentCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#ddlbatch option:selected').val() + "',std: '" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
            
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

        function fnGeneratePassword() {
            debugger;
            $.ajax
                ({
                    type: "POST",
                    url: "GeneratePassword.aspx/UpdatePassword",
                    data: "{BatchID:'" + $('#ddlbatch option:selected').text() + "',Standard:'" + $('#ddlclass option:selected').text() + "',Divison:'" + $('#ddldivision option:selected').text() + "',Student:'" + $('#txtstudent')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-100") {
                            jAlert('No New Record Found', 'Information Message', function (r) {
                            });
                        }
                        else {
                            jAlert('Password Updated Successfully', 'Information Message', function (r) {
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
        }
</script>
<%--=============================================================================HTML==========================================================--%>

<input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <div>
        <table width="80%" class="table table-condensed" id="table1">
            <tr style='display:none;'>
             <%--   <td colspan="2" align="center">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />Student &nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                            class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />Parents
                </td>--%>
                <%--  <td class="col-sm-2" align="right" style="width:45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                   <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>--%>
            </tr>
            <tr>
             <%--   <td class="style1" style='width:200px;text-align:right;' >Section</td>
                <td align="center"><input type='text' class="form-control input-sm input-sm" style='width:200px;' id='txtbatchno'/></td>--%>
                  <td class="col-sm-2" align="right" style="width:45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                   <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width:45%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td colspan="2">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:45%;">
                    Division&nbsp;&nbsp;
                </td>
                <td colspan="2">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option> 
                    </select>
                </td>
            </tr>
            <tr>
                    <td class="Label" align="right"  style="width: 40%;">
                    Student Code &nbsp;&nbsp;
                        </td>
                    <td>
                    <input id="txtstudent" style="width:148px;" value="YYY"   class="form-control input-sm" />
                       </td>
                        <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>

            <tr>
                <td colspan="5" align="center">
                    <input id="btnsubmit" value="GENERATE PASSWORD" class="btn btn-github" type="button" onclick="fnGeneratePassword();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
          </table>
    </div>
 
</asp:Content>

