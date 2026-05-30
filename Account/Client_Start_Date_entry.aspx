<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Client_Start_Date_entry.aspx.cs" Inherits="Client_Start_Date_entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript">
    $(document).ready(function () {

       /// FunGetSchoolClg();
        FunGetPerson();
   


        $("#projectbackuptxtarea1").hide();
        $("#dbbackuptxtarea2").hide();
        $("#imagetxtarea3").hide();

        $("#txtreason1").hide();
        $("#txtreason2").hide();
        $("#txtreason3").hide();
        $("#txtreason4").hide();
        debugger;
      $('#txtdate').val(fngetDate());

          $("#txtdate").prop("disabled", true);
        $("#txtdate").click(function () {
            return validateDate($("#txtdate")[0].value, "#txtdate");
        });
        debugger;
        $('#Textend').val(fngetDate());

        debugger;
        $('#Textstart').val(fngetDate());

        $('#tableUpdation').hide();

        $("#txtschoolandclg1,#txtperson1,#txtMonth").on("change", function () {
            debugger;
            fnGetExistingdetails($("#txtschoolandclg1").val(), $("#txtperson1").val(), $("#txtMonth").val());
        });

        $("#txtperson").on("change", function () {
            debugger;
            FunGetSchoolClg();
        });

       
      
    });


    function FunGetSchoolClg1() {
        $.ajax({
            type: "post",
            url: "Client_Start_Date_entry.aspx/getschoolandclg1",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#txtschoolandclg1').empty();
                $('#txtschoolandclg1').append("<option value='0'>ALL</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtschoolandclg1').append("<option value='" + obj.CompanyIncome_Code + "'>" + obj.CompanyIncome_Name + "</option>");
                });

            },
            Error: function () {
            }
        });
    }

    function FunGetSchoolClg()
            {
             $.ajax({
                         type: "post",
                         url: "Client_Start_Date_entry.aspx/getschoolandclg",
                         data: "{ProductId:'" + $('#txtperson option:selected').val()+"'}",
                         contentType: "application/json; charset=utf-8",
                         dataType: "json",
                         success: function (msg) {
                             $('#txtschoolandclg').empty();
                             $('#txtschoolandclg').append("<option value='0'>--Select--</option>");
                             $.each(JSON.parse(msg.d), function (index, obj) {
                                 $('#txtschoolandclg').append("<option value='" + obj.CompanyIncome_Code + "'>" + obj.CompanyIncome_Name + "</option>");
                             });

                         },
                         Error: function () {
                         }
                     });
            }

    function FunGetPerson() {
        $.ajax({
            type: "post",
            url: "Client_Start_Date_entry.aspx/getpersons",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#txtperson').empty();
                $('#txtperson1').empty();
                $('#txtperson').append("<option value='0'>--Select--</option>");
                $('#txtperson1').append("<option value='0'>ALL</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtperson').append("<option value='" + obj.Id + "'>" + obj.Class_Name + "</option>");
                    $('#txtperson1').append("<option value='" + obj.Id + "'>" + obj.Class_Name + "</option>");
                });

            },
            Error: function () {
            }
        });

    }






    function funinsert() {
        debugger;


       
        if ($("#Textstart")[0].value == "" || $("#Textstart")[0].value == "DD/MM/YYYY" || $("#Textstart")[0].value == "dd/mm/yyyy") {
            jAlert('Please Enter Date.', 'Error Message', function (r) {
                $("#Textstart").focus();
            });
            return;
        }

        if ($("#Textend")[0].value == "" || $("#Textend")[0].value == "DD/MM/YYYY" || $("#Textend")[0].value == "dd/mm/yyyy") {
            jAlert('Please Enter Date.', 'Error Message', function (r) {
                $("#Textend").focus();
            });
            return;
        }

        if ($('#txtschoolandclg option:selected').val() == "0") {
            jAlert('Please select school & college name.', 'Information Message', function (r) {
                $('#txtschoolandclg').focus();
            });
            return;
        }

        if ($('#Texturl option:selected').val() == "0") {
            jAlert('Please select Manage By.', 'Information Message', function (r) {
                $('#txtperson').focus();
            });
            return;
        }



        if ($('#Textuser option:selected').val() == "0") {
            jAlert('Please select Manage By.', 'Information Message', function (r) {
                $('#txtperson').focus();
            });
            return;
        }




        if ($('#Textpassword option:selected').val() == "0") {
            jAlert('Please select Manage By.', 'Information Message', function (r) {
                $('#txtperson').focus();
            });
            return;
        }




        if ($('#txtpassword  option:selected').val() == "0") {
            jAlert('Please select Manage By.', 'Information Message', function (r) {
                $('#txtperson').focus();
            });
            return;
        }
        var confirm = "";
        if ($('input[name=confirm]:checked').val() == "on") {
            confirm = "1";
        }
        else {
            confirm = "0";
        }

        var ListDetails =
        [
           $('#txtdate')[0].value,//0
           $('#txtschoolandclg option:selected').val(),//1
           $('#txtperson option:selected').val(), //2
           $('#Textstart')[0].value, //3
           $('#Textend')[0].value,//4
           $('input[name=rbtnew]:checked').val(),//5
           $('#txtschoolandclg option:selected').text(),//6
           $('#txtperson option:selected').text(),//7
           $('#Texturl')[0].value,
            $('#Textuser')[0].value,
                $('#Textpassword')[0].value
            ];

        var jsonText = JSON.stringify({ ilist: ListDetails });
        $.ajax({
            type: "POST",
            url: "Client_Start_Date_entry.aspx/InsertUpdateWeeklyEntry",
            data: jsonText,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "") {
                    if (msg.d != "error") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d == 10) {
                                jAlert('Client Entry Details Inserted.', 'Information Message', function (r) {
                                    $('#btnsubmit').attr('disabled', true);
                                    window.location.reload(true);

                                });
                                return;
                            }
                            else if (msg.d == 1000) {
                                jAlert('Client Entry Details Updated.', 'Information Message', function (r) {
                                    $('#btnsubmit').attr('disabled', true);
                                    window.location.reload(true);

                                });
                                return
                            }
                            else {
                                jAlert('Client Entry Details Not Inserted.', 'Information Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {

                            jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                $('#txtapplicant').focus();
                            });
                            return;
                        }
                    }
                }
                else {
                    jAlert('Error occured while inserting  fees  details', 'Error Message', function (r) {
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

    //-------------------------------------------------------------------------------------------------------------------------

    function OnRadioClick(radio) {
        debugger;
        $('#HiddenCode')[0].value = "";
        if (radio.value == "2") {
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#tbladdition').hide();
            $('#tableUpdation').show();
            $('#btnsubmit')[0].value = "Update";
            fnGetExistingdetails("0","0","0");
            FunGetSchoolClg1();
        }
        else if(radio.value == "1") {
            $('#btnsubmit')[0].value = "Submit";
            $('#rbtnew').attr('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('#tbladdition').show();
            window.location.reload(true);
            $('#tableUpdation').hide();
        }
    }


    //-------------------------------------------------------------------------------------------------------------------------

    function AssignvalueTextBoxes(item) {
        debugger;
        $('#txtdate')[0].value = item.EnqDate;
        $('#txtschoolandclg').append("<option value='" + item.EnyStuName + "'>" + item.EnyStuName + "</option>");
        $('#txtperson').append("<option value='" + item.Stdand + "'>" + item.Stdand + "</option>");
        $('#txtprojectbackup').append("<option value='" + item.StuSchool + "'>" + item.StuSchool + "</option>");
        $('#txtprojectbackuptxtarea1')[0].value = item.ParentName;
        $('#txtdatabase').append("<option value='" + item.ContactNo + "'>" + item.ContactNo + "</option>");
        $('#dbbackuptxtarea2')[0].value = item.StuAddress;
        $('#txtimage').append("<option value='" + item.StuComment + "'>" + item.StuComment + "</option>");
        $('#imagetxtarea3')[0].value = item.ExamType;

    }


    function fnGetExistingdetails(ClientId, ProductId, monthno) {
        debugger;
        $.ajax
		({
		    type: "POST",
            data: "{ClientId:'" + ClientId + "',ProductId:'" + ProductId + "',monthno:'" + monthno+"'}",
		    url: "Client_Start_Date_entry.aspx/DisplayEntryData",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            if (msg.d.length != null) {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').show();
		                addTableRow('#tableUpdation', msg);
		                $('#tableUpdation').show();
		            }
		            else {
		                deleteRow('tableUpdation');
		                $('#tableUpdation').hide();
		                AssignvalueTextBoxes(msg.d[0]);
		            }
		        }
		        else {
		            jAlert('Record not found.', 'Information Message', function (r) { });
		        }
		    },
		    error: function () {
		        jAlert('Loading Error.', 'Error Message', function (r) { });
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


    function Update(CompanyID) {
        $.ajax({
            type: "POST",
            url: "Client_Start_Date_entry.aspx/GetExistingCompanyDetails",
            data: "{CompanyExpense_Code:'" + CompanyID + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    debugger;
                    $('#tbladdition').show();
                    $('#tableUpdation').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
                else
                    jAlert('Record not found', 'Information Message', function (r) {
                        $('#txtname').focus();
                    });
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
            }
        });
    }
    function AssignvalueTextBoxes(item) {
        debugger;
        // $('#hiddenCompanyExpenseCode')[0].value = item.ID;
        //  $("#txtschoolandclg").append("<option Selected='Selected'>" + item.CompanyExpense_Name + "</option>");
        $('#txtschoolandclg').append("<option value='" + item.num + "' selected>" + item.CompanyExpense_Name + "</option>");
        $('#txtperson').append("<option value='" + item.LastRollNumber + "' selected>" + item.Address + "</option>");

//        $('#txtperson').append("<option Selected='Selected'>" + item.Address + "</option>");
        //$('#txtname')[0].value = item.Remarks;
        //$('#txtaddress')[0].value = item.Email;
        $('#Textstart')[0].value = item.FatherMobile;
        $('#Textend')[0].value = item.DD;
        $('#Texturl')[0].value = item.School;
        $('#Textuser')[0].value = item.UserName;
        $('#Textpassword')[0].value = item.Password;
        
        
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
                    debugger;
                    switch (i) {

                        case 0:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
//                        case 1:
//                            tds += "<td style='width:10%;' align='left'>";
//                            tds += msg.d[z].Enqid;
//                            tds += "</td>";
//                            break;

                        case 1:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].EnqDate.toUpperCase();
                            tds += "</td>";
                            break;

                        case 2:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].EnyStuName.toUpperCase();
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Stdand.toUpperCase();
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].StuSchool;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].School;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].UserName;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Password ;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Month_String;
                            tds += "</td>";
                            break;

                        case 9:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ParentName;
                            tds += "</td>";
                            break;

                        case 10:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ColGrouDescription;
                            tds += "</td>";
                            break;
                      case 11:
                            tds += "<td style='width:5%; 'align='center' >";
                            tds += "<a href='#' onclick='Update(" + msg.d[z].Enqid + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            tds += "</td>";
                            break;
                            tds += "<td style='width:5%;'align='center' >";
                            var username = '<%= Session["UserName"] %>'
                            if ($('input[name=Chknewupdate]:checked').val() == "2") {
                                tds += "<a href='#' onclick='Update(" + msg.d[z].Enqid + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            }
                            break;

                        

//                        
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



    //--------------------------------------------------------------------------------------------------------------------------

</script>

<input type="hidden" id="HiddenCode" enableviewstate="true" />
<input type="hidden" id="Hiddengender" enableviewstate="true"/>
<div id="breadcrumb">
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Sales >>Client Due Date Master</span>
        <div class="header" style=" color:FloralWhite;">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="rbtnew" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;VIEW
        </div>
    </div>&nbsp;&nbsp;&nbsp;
     <table id="tbladdition" style="width:73%; margin-left: 184px;" class="data-table">
            <tr>
                <td align="right" style="height: 28px">
                    Date:
                </td>
                <td style="height: 28px">
                    <input id="txtdate" onfocus="DoFocus(this);"  placeholder="DD/MM/YYYY" class="form-control input-sm nalinee dateInput"  style="width: 100px"/>
                </td>
               
           <td align="right" style="height: 42px">
                   Product: <span style="color:Red;">*</span>
                </td>
                <td style="height: 42px; width: 49px">
                    <select id="txtperson" class="form-control input-sm" style="width:200px;"></select>
                </td>
               
              
           </tr>

            <tr>
                
                <td align="right" style="height: 42px"> 
                    Client Name: <span style="color:Red;">*</span>
                </td>
                <td style="height: 42px">
                    <select id="txtschoolandclg" class="form-control input-sm" style="width: 200px;"></select>
                </td>
               
                 <td align="right" style="height: 42px">
                   URLName:
                </td>
              <td style="height: 42px">
                    <input id="Texturl" onfocus="DoFocus(this);" class="form-control input-sm" style="width:200px;text-transform: lowercase;"/>
                </td>
           </tr>
         <tr>
             
            <td align="right" style="height: 42px">
                   UserID:
                </td>
                  <td style="height: 42px">
                    <input id="Textuser" onfocus="DoFocus(this);" class="form-control input-sm" style="width:200px; text-transform:inherit"/>
                </td>
           <td align="right" style="height: 42px">
                   Password:
                </td>
                    <td style="height: 42px">
                    <input id="Textpassword"  onfocus="DoFocus(this);" class="form-control input-sm"  style="width:200px; text-transform:inherit"/>
                </td>
         </tr>
                       <tr>
                <td align="right">
                   Start Date:
                </td>
                <td>
                    <input id="Textstart" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" class="form-control input-sm dateInput" style="width: 100px"/>
                </td>
                 <td align="right">
                  End Date:
                </td>
                <td>
                  <input id="Textend" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" class="form-control input-sm dateInput" style="width: 100px" />
                </td>
              
           </tr>
     

            <tr>
                <td colspan="4" align="center">
                            <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="funinsert();" />
                            <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                            <input class="btn btn-success" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>

     </table>


     <table style="width: 100%;font-size: 12px;" class="table table-bordered" id="tableUpdation" align="center" border="0">
        <thead>
            <tr style=" color:white;background-color: LIGHTSEAGREEN;text-transform: uppercase;align-content: center;">
            <td style="align-content: center;">
                    <b>Sr No</b>
                </td>
             <td style="white-space: nowrap;">
                 <label>Client Name</label>
    <select id="txtschoolandclg1" class="input-sm " style="width:13px;display: inline-block;background-color: LIGHTSEAGREEN;border: none;color: white;"></select>
                </td>
          <td style="white-space: nowrap;">
    <label>Product</label>
    <select id="txtperson1" class="input-sm " style="width:13px;display: inline-block;background-color: LIGHTSEAGREEN;border: none;color: white;"></select>
</td>

                <td style="align-content: center;">
                    <b>Contact No</b>
                </td>
                <td style="align-content: center;">
                   <b>Email ID</b>
                </td>
                <td style="align-content: center;">
                    <b>URLName</b>

                </td>
                <td style="align-content: center;">
                    <b>UserName</b>
                </td>
                <td style="align-content: center;">
                    <b>Password</b>
                </td>
                   <td style="white-space: nowrap;">
                 <label>  Month</label>
    <select id="txtMonth" class=" input-sm " style="width:13px;display: inline-block;background-color: LIGHTSEAGREEN;border: none;color: white;">
                    <option value="0">All</option>
                    <option value="1">January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>

    </select>
                </td>
                <td style="align-content: center;"><b>Start Date</b>
                </td>
                   <td style="align-content: center;">
                  <b>End Date</b>
                </td>
                <td style="align-content: center;">
                  <b>Edit</b>
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>


</asp:Content>
