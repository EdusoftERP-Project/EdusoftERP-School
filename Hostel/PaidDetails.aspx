<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PaidDetails.aspx.cs" Inherits="HOSTEL_PaidDetails" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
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
  <%--==========================================================Javascript=====================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        debugger;
        //            var elementName = $('.pageHead').val();
        //            $('#pageHead').text(elementName).attr("href", "../Menus/HostelMenu.aspx");
        //            $('#subHead').text('PAID DETAILS');

        $('#tblMessssss').hide();  // 
        $('#tblmess').hide();
        $('#totalmess').hide();

        $('#txtStartDate')[0].value = fngetDate();
        $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtEndDate')[0].value = fngetDate();
        $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        //-----------------
        $('#txtStartDate1')[0].value = fngetDate();
        $('#txtStartDate1').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtEndDate1')[0].value = fngetDate();
        $('#txtEndDate1').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $("#radioHostel1111").attr("checked", true);


        // ------------------- On Radio Change ----------------------
        if ($("#radioHostel1111").is(":checked")) {
            debugger;
            $("#tblMess").hide();
            $("#tblmess").hide();
            $("#tblHostel").show();
            $("#tblhostel").show();
            $("#totalmess").hide();
        }

        $("#radioHostel1111").on("change", function () {
            debugger;
            if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                $("#tblHostel").show();
                $("#tblMessssss").hide();
                $("#tabletotal").show();
                $("#totalmess").hide();

                $("#tblmess").hide();  // tblhostel
                $("#tblhostel").show();
            }
            else {
                $("#tblHostel").hide();
                $("#tblhostel").hide();
                $("#tblMess").show();
                $("#tblmess").show();
                $("#totalmess").show();

                $("#tblmess").show();
            }
        });

        $("#radioMess1111").on("change", function () {
            debugger;
            if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                $("#tblHostel").hide();
                $("#tblMessssss").show();
                $("#tabletotal").hide();
                $("#totalmess").show();
                //                $("#Table1").hide();
                $("#tblmess").show();  // tblhostel
                $("#tblhostel").hide();
            }
            else {
                $("#tblHostel").show();
                $("#tblMessssss").hide();
                $("#tblmess").hide();
                $("#tabletotal").show();
                //                $("#Table1").hide();
                $("#tblhostel").show();
            }
        });
        // ------------------- On Radio Change ----------------------

        // ------------------- HOSTEL ----------------------
        $("#btnSubmit").click(function () {
            debugger;
            if ($("#txtStartDate")[0].value == "DD/MM/YYYY" || $("#txtStartDate")[0].value == "") {
                debugger;
                jAlert('Enter start date', 'Information Message', function (r) {
                });
                return;
            }
            else if ($("#txtRoomNo").val() == "0") {
                debugger;
                jAlert('Select Room No', 'Information Message', function (r) {
                    $("#txtRoomNo").focus();
                });
                return;
            }

            else if ($("#txtstudent").val() == "") {
                debugger;
                jAlert('Enter Student Code ', 'Information Message', function (r) {
                    $("#txtstudent").focus();
                });
                return;
            }

            var DATA = "";
            if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                debugger;
                DATA = "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'  }";
            }
            else {
                DATA = "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',StudentCode:'" + $("#txtstudent").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'}";
            }


            $.ajax({
                type: "POST",
                //data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'  }",
                data: DATA,
                url: "PaidDetails.aspx/DisplayData",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg.d.length > 0) {
                        var ac = 0;
                        //$('#tableUpdation').find("tbody").empty();
                        $('#tblhostel').find("tbody").empty();
                        var Data = JSON.parse(msg.d);
                        $.each(Data, function (index, obj) {
                            debugger;
                            //                                $('#tableUpdation').show();
                            //$("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.Name + "</td><td>" + obj.RoomNo + "</td><td>" + obj.TotalFees + "</td> <td> " + obj.AmountPay + "</td> <td> " + obj.Concession + "</td> <td> " + obj.RemainingAmt + "</td><td> " + obj.Contact_No + "</td></tr>");
                            $('#tblhostel').show();
                            $("#tblhostel").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.Name + "</td><td>" + obj.RoomNo + "</td> <td> " + obj.PaidFee + "</td> <td> " + obj.Balence + "</td></tr>");
                            //if (msg.d.length > 0) {
                            debugger;

                            //  for (var a = 0; a <= index; a++) {

                            $('#tabletotal').show();
                            ac += obj.AmountPay;
                           // $('#tdamount')[0].innerHTML = ac;

                            //}
                        });
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                        });
                        return;
                    }

                },
                error: function (msg) {
                    debugger;
                    jAlert('Record Not Found', 'Information Message', function (r) {

                    });
                    return;
                }
            });
        });



    });

    // ------------------- HOSTEL ----------------------


    // ------------------- MESS ----------------------

    function GetData() {
        debugger;

        // var DATA1 = "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',StudentCode:'" + $("#txtstudent").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'}";

        $.ajax({
            type: "POST",
            //data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'  }",
            data: "{StartDate1: '" + $("#txtStartDate1").val() + "',EndDate1: '" + $("#txtEndDate1").val() + "',StudentCode1:'" + $("#txtstudent1").val() + "', val:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
            url: "PaidDetails.aspx/DisplayDataMess",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;

                if (msg.d.length > 0) {
                    debugger;
                    var ac = 0;
                    //$('#tableUpdation').find("tbody").empty();
                    $('#tblmess').find("tbody").empty();
                    var Data = JSON.parse(msg.d);
                    $.each(Data, function (index, obj) {
                        debugger;
                        //                                $('#tableUpdation').show();
                        //$("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.Name + "</td><td>" + obj.RoomNo + "</td><td>" + obj.TotalFees + "</td> <td> " + obj.AmountPay + "</td> <td> " + obj.Concession + "</td> <td> " + obj.RemainingAmt + "</td><td> " + obj.Contact_No + "</td></tr>");
                        $('#tblmess').show();
                        $("#tblmess").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.StudentCode + "</td><td>" + obj.Name + "</td><td> " + obj.FeePaid + "</td><td> " + obj.Remaining + "</td></tr>");
                        //if (msg.d.length > 0) {
                        debugger;

                        //  for (var a = 0; a <= index; a++) {

                        $('#totalmess').show();
                        ac += obj.AmountPay;
                       // $('#tdmessamount')[0].innerHTML = ac;

                        //}
                    });
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                    });
                    return;
                }

            },
            error: function (msg) {
                debugger;
                jAlert('Record Not Found', 'Information Message', function (r) {

                });
                return;
            }
        });


    }


    // ------------------- MESS ----------------------

    function ShowmodaldialogueBox() {
        debugger;
        $.ajax({
            type: "POST",
            url: "PaidDetails.aspx/ViewFile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=FeePaidList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function () {
                $('#btnview').attr('disabled', false);
            }
        });
    }

    // ---------Mess Display --------------
    function ShowmodaldialogueBox1() {
        debugger;
        $.ajax({
            type: "POST",
            url: "PaidDetails.aspx/ViewFile1",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=FeePaidList1.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function () {
                $('#btnview').attr('disabled', false);
            }
        });
    }

    // ---------Mess Display --------------

    function GetRoomNo() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "PaidDetails.aspx/GetRoomNo",
            contentType: "application/json;charset=utf-8",
            DataType: "json",
            success: function (msg) {
                debugger;
                $("#txtRoomNo").empty();
                $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
                $("#txtRoomNo").append("<option value='1'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#txtRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                });

            },
            error: function (msg) {
                jAlert('RoomNo cannot be added.Try again.', 'Information Message', function (r) {
                });
            }

        });
    }


    GetRoomNo();



</script>

<%--===================================================HTMl=======================================================--%>
 <input type="hidden" value="HOSTEL" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Paid Details </span>
 <div class="header"style="padding-left:0px;color:White;font-family: Book Antiqua;">
 <center><table >
        <tr>
        <td colspan='6' id="table1" border="0">
            <input type="radio" value="1" id="radioHostel1111" checked="checked" class="inputRadio" name="Chknewupdate" /> HOSTEL
            <input type="radio" value="2" id="radioMess1111"  class="inputRadio" name="Chknewupdate" /> MESS
        </td>
        </tr>
        </table></center>
 </div>

          <table style="width: 100%;" class="table table-bordered" id="tblHostel" align="center"
        border="0">
         
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 140px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        
          <td style="vertical-align: middle; text-align: right; width: 15% ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:140px;">
              <input type="text" class="form-control input-sm" style="width:140px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 35%;">
               Room  No :
            </td>
            <td>
                <select type="text" class="form-control input-sm" id="txtRoomNo" style="width: 140px; text-align:left;
                    text-transform: uppercase;"></select>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;">
                   For Student :
                </td>
                <td style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style=" width:140px;" />
                </td>
              
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        </table>

         <table style="width: 100%;font-family: Book Antiqua;" class="table table-bordered" id="tblMessssss" align="center"
        border="0">
         
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 140px; " id="txtStartDate1"
                    placeholder="DD/MM/YYYY" />
              </td>
        
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:140px;">
              <input type="text" class="form-control input-sm" style="width:140px; " id="txtEndDate1"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                    Student Enrollment No :
                </td>
                <td style="width: 25%;">
                    <input id="txtstudent1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style=" width:140px;" />
                </td>
             
        
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="Button1" value="SUBMIT" onclick="GetData();" />
                  <input class="btn btn-primary btn-sm" id="btnview1" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox1();" />
                <input type="button" class="btn btn-danger btn-sm" id="Button3" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:grey;" id="Button4" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;font-family: Book Antiqua;" class="table table-bordered" id="tblhostel" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                 <td>
               SR.NO
                </td>
                <td>
                   DATE
                </td>
                <td>
                   STUDENT Code
                </td>
                <td>
                STUDENT NAME
                </td>
                 <td>
                ROOM NO
                </td>
              
              <%--   <td>
                 TOTAL
                </td>
                <td>
               CONCESSION
                </td>--%>
                  <td>
           PAID
                </td>
                <td>
               REMAINING
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

   

    <table style="width: 100%;font-family: Book Antiqua;" class="table table-bordered" id="tblmess" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
               SR.NO
                </td>
                <td>
                   DATE
                </td>
                <td>
                   STUDENT Code
                </td>
                <td>
                STUDENT NAME
                </td>
                <%-- <td>
                ROOM NO
                </td>--%>
               
              <%--   <td>
                 TOTAL
                </td>
                <td>
               CONCESSION
                </td>--%>
                  <td>
           PAID
                </td>
                <td>
               REMAINING
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

    


</asp:Content>


