<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="OfferLetter.aspx.cs" Inherits="HR_OfferLetter" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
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
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            //Add new Aru
            $('#rbtUpdation').prop('checked', 'checked');
            $('#rbtAddition').prop('checked', null);
            $('#btnUpdate')[0].value = "Update";
            $('#autocompleteTable').show();
            debugger;
            $('#tableAdd').hide();            
            fngetdata123("0");
        //end
            $('#btnGenerate').hide();
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
            $('#subHead').text('OFFER LETTER Master');

            $('#txtdate')[0].value = fngetDate();

            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtinterviewDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtJoiningDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#btnGenerate").click(function () {
                debugger;
                var value = $("#txtid").val();
                window.open("GenerateOfferLetter.aspx?id=" + value);
            });

            $('#txtName').bind('keyup', function (e) {
                //fnPostdetails($('#txtName'));
                fnPostdetailsAru($('#txtName'));
            });

            function OnblurPostCode(ld) {
                $('#txtName').blur(function () {
                    if ($('#txtName')[0].value == "") {
                        jAlert('please enter value', 'warning message', function (r) {
                            $('#txtName').focus();
                        });
                        return;
                    }
                    else {
                        if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                            //fnPostdetails();
                            debugger;
                            fnPostdetailsAru($('#txtName'));
                        }
                    }
                });
            }

            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });

            $("#ddlPost").append("<option value='0'>--SELECT--</option>");
            $("#ddlName").append("<option value='0'>--SELECT--</option>");

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#ddlPost").focus();

            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
                $('#autocompleteTable').hide();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();

                $("#tableUpdate").show();
                $("#tableAdd").hide();
            }

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $('#btnGenerate').hide();
                    $("#tableAdd").show();
                    $('#autocompleteTable').hide();
                }

                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $('#btnGenerate').hide();
                    // $("#tableUpdate").show();
                    $("#tableAdd").show();
                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    //$("#tableUpdate").hide();
                    $("#tableAdd").show();
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Alert!', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }
                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Alert!', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }
                else if ($("#txtJoiningDate").val() == "") {
                    jAlert('Enter candidate Joining Date.', 'Alert!', function (r) {
                        $("#txtJoiningDate").focus();
                    });
                    return;
                }
                else if ($("#txtEventTime").val() == "") {
                    jAlert('Enter time.', 'Alert!', function (r) {
                        $("#txtEventTime").focus();
                    });
                    return;
                }
                else {
                    $.ajax({
                        type: "POST",
                        data: "{Name:'" + $("#txtName").val() + "',Candidate_Id: '" + $("#txtid").val() + "',OfferLetter_Date: '" + $("#txtdate").val() + "', Package: '" + $("#txtPackage").val() + "', Joining_Date: '" + $("#txtJoiningDate").val() + "' ,  Timing: '" + $("#txtEventTime").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', TimeFormat: '" + $("#ddlTimeFormat").val() + "'}",
                        url: "OfferLetter.aspx/NewOfferLetterEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Offer letter already generated', 'Alert!', function (r) {
                                    clear();
                                });
                                return;
                            }
                            else {
                                jAlert('Offer letter Added', 'Information Message', function (r) {
                                    $("#btnGenerate").show();
                                    $("#btnSubmit").hide();
                                    clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Information Message', function (r) {

                        $("#ddlPost").focus();
                    });
                    return;
                }
                else if ($("#txtName").val() == "") {
                    jAlert('Enter candidate Name.', 'Information Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }




                else {
                    $.ajax({
                        type: "POST",
                        url: "OfferLetter.aspx/UpdateOfferLetter",
                        data: "{Name:'" + $("#txtName").val() + "',Candidate_Id: '" + $("#txtid").val() + "', OfferLetter_Date: '" + $("#txtdate").val() + "',Package: '" + $("#txtPackage").val() + "', Joining_Date: '" + $("#txtJoiningDate").val() + "' , Timing: '" + $("#txtEventTime").val() + "' , val:'" + $('input[name=Chknewupdate]:checked').val() + "',TimeFormat: '" + $("#ddlTimeFormat").val() + "', Id: '" + $("#txtupdateid").val() + "'}",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('Offer Letter details already exists', 'Information Message', function (r) {

                                });
                                return;
                            }
                            else {
                                jAlert('Offer Letter Details updated', 'Information Message', function (r) {
                                    $("#btnGenerate").show();
                                    $("#btnUpdate").hide();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Offer Letter Details not updated', 'Information Message', function (r) {

                            });
                        }

                    });
                }
            });
        });


        function GetPostList() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "OfferLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //   $("#ddlPost").empty();
                    //   $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }
        function fnPostdetailsAru(control) {

            $.ajax({
                type: "POST",
                data: "{Name:'" + $(control)[0].value + "'}",
                url: "OfferLetter.aspx/GetNameList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $(control).autocomplete
                        ({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                debugger;                               
                                $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#ddlPost').children('option').remove();
                                $("#ddlPost").append("<option>" + (LTrim(RTrim(loc_array[1]))) + "</option>");
                                $('#txtid')[0].value = LTrim(RTrim(loc_array[2]));
                                $('#txtinterviewDate')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#txtPackage')[0].value = "";
                                return false;
                            }
                        });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        function fnPostdetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "OfferLetter.aspx/EditHR2",
                data: "{Name:'" + $(control)[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtinterviewDate')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtPackage')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtJoiningDate')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtEventTime')[0].value = loc_array[5].trim().split(' ')[0];
                            $('#ddlTimeFormat')[0].value = loc_array[5].trim().split(' ')[1];
                            $('#txtupdateid')[0].value = LTrim(RTrim(loc_array[6]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
                    });
                    return;
                }
            });
        }


        function Clear() {
            $("#ddlPost").val('');
            $("#txtName").val('');
            $("#txtdate").val('');
            $("#txtid").val('');
            $("#txtinterviewDate").val('');
            $("#txtPackage").val('');
            $("#txtJoiningDate").val('');
            $("#txtEventTime").val('');
        }

        function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OfferLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }
        GetPostList();
        function fngetdata123(code) {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{code:'" + code + "'}",
                url: "OfferLetter.aspx/GetDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (code == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#tableAdd').hide();
                        }
                        else {

                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                            $('#tableAdd').show();
                        }
                    }
                    else {
                        jAlert('Record not found', 'Alert', function (r) { $('#txtcode').focus(); });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                }
            });
        }
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtid')[0].value = item.ID;

            $('#txtdate')[0].value = item.Date;
            $('#txtName')[0].value = item.Name;
            
            $('#ddlPost').children('option').remove();
            $("#ddlPost").append("<option>" + (item.strClass) + "</option>");

            $('#txtinterviewDate')[0].value = item.BatchCode;
            $('#txtPackage')[0].value = item.dancefee;
            $('#txtJoiningDate')[0].value = item.DanceType;
            $('#txtEventTime')[0].value = item.GRNumber;
            $('#ddlTimeFormat')[0].value = item.Time;
            $('#txtupdateid')[0].value = item.ID;
        }
        function addTableRow(jQtable, msg, item) {           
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
                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='left' >";
                                tds += count;
                                tds += "</td>";                               
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;                             
                            case 4:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:8%;' align='left'>";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].dancefee + ".00";
                                tds += "</td>";
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='center'>";                                                                
                                tds += "<a href='#'  onclick='fngetdata123(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
    </script>
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Offer Letter </span>--%>
     
    <table style="width: 70%;background-color: #e1fdc6;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                Add &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate"  style="display:none;"/><%--&nbsp;Update--%>
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input id="txtName" onfocus="DoFocus(this);" class="form-control input-sm" style="width: 200px;" autocomplete= "off"/>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Designation
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;" disabled="disabled">
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Interview Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90%;" id="txtinterviewDate"
                    placeholder="DD/MM/YYYY" readonly="readonly" />
            </td>
          <%--  <td colspan="2">
            </td>--%>
        </tr>
        
        <tr>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reporting Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 76%;" id="txtJoiningDate"
                    placeholder="DD/MM/YYYY" autocomplete= "off"/>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Package/Per hour
               
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtPackage" autocomplete= "off"/>
            </td>
        </tr>     
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reporting Timing
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <input type="text" size="10" id="txtEventTime" style="width: 120px;" class="form-control input-sm" />
                        </td>
                        <td>
                            <select id="ddlTimeFormat" style="width: 65px;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                Id
            </td>
            <td>
                <input type="text" style="width: 200px; display: none" class="form-control input-sm"
                    id="txtupdateid" readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success btn-sm" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-success btn-sm" id="btnGenerate" value="GENERATE" />
                <input type="button" class="btn btn-warning btn-sm" id="btnclear" value="CLEAR" onclick="window.location.reload();<%--Clear()--%>" />
                <input type="button" class="btn btn-danger btn-sm" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" align="center" style="width: 100%; display: none;">
                <tr align="left">
                 <td style="width: 2%;" >
                        <b>Sr.No</b>
                    </td>
                    <td style="width: 5%;" >
                        <b>Date</b>
                    </td>
                    <td style="width: 25%;">
                       <b>Name</b>
                    </td>
                    <td style="width: 5%;"  >
                       <b> ID</b>
                    </td>
                    <td style="width: 10%;" >
                        <b>Designation</b>
                    </td>
                    <td style="width: 8%;" >
                       <b> Interview Date</b>
                    </td>
                    <td style="width: 8%;" >
                        <b>Reporting Date</b>
                    </td>
                    <td style="width:5%" >
                        <b>Package</b>
                    </td>
                    <td style="width:5%">
                        <b>Reporting Time</b>
                    </td>
                     <td style="width:5%" >
                        <b>Update</b>
                    </td>
                </tr>
            </table>
</asp:Content>
