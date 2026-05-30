<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HolidaylistApplicable.aspx.cs" Inherits="HR_HolidaylistApplicable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

    <style>
* {
  box-sizing: border-box;
}

#myInput {
  background-image: url('/css/searchicon.png');
  background-position: 10px 12px;
  background-repeat: no-repeat;
  width: 100%;
  font-size: 16px;
  padding: 12px 20px 12px 40px;
  border: 1px solid #ddd;
  margin-bottom: 12px;
}

#Text1 {
  background-image: url('/css/searchicon.png');
  background-position: 10px 12px;
  background-repeat: no-repeat;
  width: 100%;
  font-size: 16px;
  padding: 12px 20px 12px 40px;
  border: 1px solid #ddd;
  margin-bottom: 12px;
}

#myUL {
  list-style-type: none;
  padding: 0;
  margin: 0;
}

#myUL li a {
  border: 1px solid #ddd;
  margin-top: -1px; /* Prevent double borders */
  background-color: #f6f6f6;
  padding: 12px;
  text-decoration: none;
  font-size: 18px;
  color: black;
  display: block
}

#myUL li a:hover:not(.header) {
  background-color: #eee;
}
</style>

<%--=======================================================javascript================================================================--%>
<script type ="text/javascript">
    $(document).ready(function () {

        $('#myInput').mask("99/99/9999", { placeholder: 'dd/MM/yyyy' });

        DisplayHRInformation();

        $('#chkselectall').change(function () {
            if ($(this).is(':checked')) {
                $("input[type='checkbox']").attr('checked', 'checked');
            } else {
                $("input[type='checkbox']").removeAttr('checked');
            }
        });
        $("input[type='checkbox']").not('#chkselectall').change(function () {
            $('#chkselectall').removeAttr('checked');
        });
    });


    function OnRadioClick(ratio) {
        debugger;
        $('#tableUpdate').show();
        $('#table6').show();
        
        if (ratio.value == "2") {
            debugger;
            $('#table4').show();
            $('#table3').show();
            $('#table2').hide();
            $('#table10').hide();
            $('#tableUpdate').hide();
            
            //deleteRow('autocompleteTable');
        }
        if (ratio.value == "1") {
            debugger;
            $('#table4').hide();
            $('#table2').show();
            $('#table3').show();
            $('#table10').hide();
            //deleteRow('autocompleteTable');
        }
    }

    function DisplayHRInformation() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "HolidaylistApplicable.aspx/DisplayHRInformation",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $("#tableUpdate").find("tbody").empty();
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {

                    // $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");

                    //                            $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DeleteHR('" + obj.Id + "')>Delete</a></td></tr>");

                    $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.Date + " </td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Date + "')>Apply</a></td></tr>");
                    $('#tableUpdate').show();
                    $('#table6').show();

                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;

            }
        });
    }

//    function myFunction() {
//        debugger;
//        var input, filter, ul, li, a, i, txtValue;
//        input = document.getElementById("myInput");
//        filter = input.value.toUpperCase();
//        ul = document.getElementById("tableUpdate");
//        li = ul.getElementsByTagName("hdate");
//        for (i = 0; i < li.length; i++) {
//            a = li[i].getElementsByTagName("a")[0];
//            txtValue = a.textContent || a.innerText;
//            if (txtValue.toUpperCase().indexOf(filter) > -1) {
//                li[i].style.display = "";
//            } else {
//                li[i].style.display = "none";
//            }
//        }
//    }

    function getStaffData() {
        debugger;
        $('#wait').show();

        $.ajax({
            type: "POST",
            url: "HolidaylistApplicable.aspx/getStaffData",
            data: "{Date:'" + $("#txtdate")[0].value + "', Radioval:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    debugger;
                    //deleteRow("autoTable");
                    //$('#wait').hide();

                    addTableRow($('#table2'), msg);
//                    $('#btnSubmit').prop('disabled', true)
                }
                else {
                    jAlert('Record not found', 'Error Message', function (r) {
                        $('#wait').hide();

                    });
                }
            },
            error: function (msg) {
                jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                    $('#wait').hide();

                });
            }
        });
    }

    function fngetholiday() {
        debugger;
        deleteRow('table2');
        $('#wait').show();

        $.ajax({
            type: "POST",
            url: "HolidaylistApplicable.aspx/getexistingholiday",
            data: "{Date:'" + $("#txtdate")[0].value + "', Radioval:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    debugger;
                    $("#table4").hide();
                    $("#table2").show();
                    addTableRow($('#table2'), msg);
                    //                    $('#btnSubmit').prop('disabled', true)
                }
                else {
                    jAlert('Record not found', 'Error Message', function (r) {
                        $('#wait').hide();

                    });
                }
            },
            error: function (msg) {
                jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                    $('#wait').hide();

                });
            }
        });
    }

    function addTableRow(jQtable, msg) {
        debugger;
        jQtable.each(function () {
            var $table = $(this);
            var n = $('tr:last td', this).length + 1;
            var srno = 1;
            for (var z = 0; z < msg.d.length; z++) {
                var tds;
                if (((z + 1) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i <= n; i++) {
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += srno;
                            tds += "</td>";
                            srno++;
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Applicant;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].GroupDescription;
                            tds += "</td>";
                            break;
                        case 4:

                            tds += "<td style='width:20%;'align='center' >";
                            
                            tds += "<select class='form-control input-sm ddlImprovement' type='select' name='category1' id='ddlImprovement_" + z + "'  style='width:80%;'>";
                            tds += "<option >Select  </option>";

                            populateddlImprovement(z);
                            tds += "</select>";
                            tds += "</td>";
                            break;

                        case 5:
                            debugger;
                            tds += "<td style='width:7%;'align='center' >";

                            tds += "<a name='button' href='#' id='buttonsubmit' value='Save' class='btn btn-success' onclick='insertupdateremark(" + msg.d[z].Applicant + ")'>SAVE</a>";
                            tds += "</td>";
                            break;
                    }

                }
                tds += '</tr>';

                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            }
        });
    }

    function populateddlImprovement(NO) {
        debugger;

        $.ajax({
            type: "POST",
            data: "{Category:0}",
            url: "HolidaylistApplicable.aspx/GetGroupNames2",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "[]") {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlImprovement_" + NO + "").append("<option value='" + obj.applicable + "'>" + obj.applicable + "</option>");
                    });
                }

            },
            error: function (msg) {
                jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                });
            }
        });
    }

    function insertupdateremark(code) {
        debugger;

        var table = document.getElementById('table2');

        var count = table.rows.length

        if (count == 1) {
            jAlert('Please enter Categories', 'Information Message', function (r) {
            });
            return;
        }
        var result = "";
        var rows = $('#table2 tr:gt(0)');

        rows.each(function (index) {
            debugger;
            var pro = "", intrest = "", improvement = "";
            $(this).children("td").each(function () {
                debugger;
                if (this.childNodes.length > 0) {
                    debugger;
                    //select-one For DropDown && text for textbox
                    //                    if (this.childNodes[0].type == "select-one") {
                    //                        debugger;
                    //alert(this.childNodes[0].value);
                    if (this.childNodes[0].name == "category1") {
                        debugger;
                        pro = this.childNodes[0].value;
                        if (pro == "0") {
                            jAlert('Please Select condition', 'Warning Message', function (r) {
                                this.childNodes[0].focus();
                            });
                            return;
                            //                            }
                        }

                        debugger;
                        if (pro != "" && pro != "Select") {
                            debugger;

                            $.ajax({
                                type: "POST",
                                data: "{code:'" + code + "',pro:'" + pro + "',Date:'" + $("#txtdate")[0].value + "',Name:'" + $("#txtName")[0].value + "',Radioval:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
                                url: "HolidaylistApplicable.aspx/insertremark",
                                contentType: "application/json;charset=utf-8",
                                dataType: "json",
                                success: function (msg) {
                                    debugger;
                                    if (msg.d == "10") {
                                        jAlert("Holiday` assign successfully", "Message", function (r) {
                                            $("#buttonsubmit").attr("disabled", "disabled");
                                        });
                                    }
                                    else if (msg.d == "-45") {
                                        jAlert("Holiday aliready assign", "Message", function (r) {
                                        });
                                    }
                                    code = "";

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

    function fninsert() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{Radioval:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
            url: "HolidaylistApplicable.aspx/InsertUpdate",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#Button2').show();
                            //                            deleteRow('#autocompleteTable1');
                            addTableRow1('#autocompleteTable1', msg);

                            $("#wait").hide();
                        }
                        else {
                            $("#wait").hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                $("#wait").hide();
            }
        });
    }

    function fnsave() {
        $.ajax({
            type: "POST",
            data: "{Date:'" + $("#txtdate")[0].value + "',Name:'" + $("#txtName")[0].value + "',chk:'" + $("#chkselectall")[0].value + "',Radioval:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
            url: "HolidaylistApplicable.aspx/SaveRecord",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d == "100") {
                    jAlert("Record saved successfully", "Message", function (r) {
                        $("#Button2").attr("disabled", "disabled");
                    });
                }
                else if (msg.d == "-100") {
                    jAlert("Record aliready Exists", "Message", function (r) {
                    });
                }
                else if (msg.d == "200") {
                    $("#Button2").attr("disabled", "disabled");
                    jAlert("Record Updated successfully", "Message", function (r) {

                    });
                }
                else if (msg.d == "-200") {
                    jAlert("Record Could not be updated", "Message", function (r) {
                    });
                }
                else {
                    jAlert("Error Occured,Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert("Loading Error", "Message", function (r) {
                });
            }
        });
    }

    function EditHR(Id) {
        debugger;
        $("#rbtAddition").attr("checked", true);
        $("#table2").show();
        $("#table1").show();
        $("#table3").show();
        $("#table10").show();
        $("#tableUpdate").hide();
        $("#table6").hide();
        EditHR3(Id);
    }

    function EditHR3(Id) {
        // string str=msg.d[0].Post;
        debugger;
        $.ajax({
            type: "POST",
            data: "{Id: '" + Id + "'}",
            url: "HolidaylistApplicable.aspx/EditHR2",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;

                $("#txtName").val(JSON.parse(msg.d)[0].Name);
                $("#txtdate").val(JSON.parse(msg.d)[0].Date);

                getStaffData();

            },
            error: function (msg) {
                console.log(msg);
            }
        });
    }

    function deleteRow(tableID) {
        debugger;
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
<%--=======================================================html================================================================--%>
  <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
  <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Holiday List Applicable</span><br />--%>

         <table style="width: 80%; display:none;" class="table table-bordered" id="table1" align="center"
        border="0" >
        <tr>
            <td colspan="4" align="center" >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" onclick="OnRadioClick(this);" /><span style=" font-family:Book Antiqua;" >ADDITION</span> &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick="OnRadioClick(this);" /><span style=" font-family:Book Antiqua;" >UPDATION</span>
            </td>
        </tr>
    </table>

    <table id="table3" class="table table-bordered" style="width: 80%; display:none; padding-left:200px;">
    <tr>
    <td class="style1" style="padding-left:200px;" colspan="4" align="center">Holiday Date
                
                <input type="text" class="form-control input-sm" style="width: 170px; display: inline;" id="txtdate" placeholder="DD/MM/YYYY" />
                    
               Holiday Name
            &nbsp;&nbsp;
                <input type="text" class="form-control input-sm" style="width: 225px; display: inline;" id="txtName" disabled="disabled" />
            </td>
    </tr>
    </table>

    <table id="table4" style="display:none;">
    <tr>
    <td colspan="3" style="padding-left: 625px;" align="center">
                <input type="button" class="btn btn-primary btn-sm" id="Button1" value="Submit" onclick="fngetholiday();"/>
            </td>
    </tr>
    </table>

    <%--<table id="table6" style="display:none;">
    <tr>
    <td style="padding-left: 400px;">
    <input type="text" id="myInput" onkeyup="myFunction()" placeholder="dd/MM/yyyy" title="Type in a Date" />
    </td>
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <td>
    <input type="text" id="Text1" onkeyup="myFunction1()" placeholder="serach by name" title="Type in a Name" />
    </td>
    </tr>
    </table>--%>

         
         <table id="table2" class="table table-bordered" align="center" style="width: 80%; text-align:center; display:none;">
     <thead>
                <tr style="text-align:center;">
            <td style="width:1%; color:Blue;">
                Sr.No
            </td>
            <td style="width: 4%; color:Blue;">
                Staff ID
            </td>
            <td style="width: 1%; color:Blue;">
                Staff Name
            </td>
           <td style="width: 1%; color:Blue;">
                DESIGNATION
            </td>
            <td style="width: 1%; color:Blue;">SELECT
                </td>
            
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

    <%--<table id="table10" style="display:none;">
    <tr>
    <td colspan="3" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SAVE" onclick="fnsave();"/>
            </td>
    </tr>
    </table>--%>

        <table id="tableUpdate" class="table table-bordered" align="center" style="width: 80%; text-align:center; display:none;">
     <thead>
                <tr style="text-align:center;">
            <td style="width:1%; color:Blue;">
                Sr.No
            </td>
            <td style="width: 4%; color:Blue;">
                Holiday Name
            </td>
            <td id="hdate" style="width: 1%; color:Blue;">
                Holiday Date
            </td>
           
            <td style="width: 2%; color:Blue;">
                Edit
            </td>
            <%--<td style="width: 2%;">
                Delete
            </td>--%>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    
</asp:Content>

