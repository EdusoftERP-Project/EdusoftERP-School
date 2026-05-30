<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AssigneTeachertoDivision.aspx.cs" Inherits="AssigneTeachertoDivision" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        $("#autocompleteTable").hide();
        $("#teacherbox").hide();
        $('#ddlbatch').focus();
        //Add New Aru
        $('#rbtexisting').attr('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $("#table1").hide();
        $("#tblbutton").hide();
        $("#autocompleteTable").show();      
        getdetails();
        deleteRow('autocompleteTable');
        //End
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


        //-------------------------------------------


        $("#ddldivision").change(function (event) {
            debugger;
          
            fnCheckDivision();
        });


        //-------------------------------------------


        $('#ddlclassteacher').bind("change", function () {
            debugger;
            if ($(this).val() != "0") {
                fngetteachercode($('#ddlclassteacher option:selected').text());
            }
        });

        fngetbatchcode("1");


        fngetteachername();

    });


    function fnCheckDivision() {
        debugger;

        var ListDetails =
		 [
		   $('#ddlbatch option:selected').val(), //0
		   $('#ddlclass option:selected')[0].value,
           $('#ddldivision option:selected').text(),
		   $('input[name=radiobutton]:checked').val(),
           $('#ddlclassteacher option:selected')[0].value, //4
           $('#txtteachercode')[0].value,
           $('#txtteacher')[0].value, //6
           $('#txtteachercode2')[0].value//7
         ];

        var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "AssigneTeachertoDivision.aspx/CheckIfDivisionCreated",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg.d != "" && msg.d != "Error" && msg.d == "1000") {
                       
                       jAlert('Teacher alredy assigned to this division.', 'Information Message', function (r) {
                            window.location.reload();
                        });
                    }
                    if (msg.d != "" && msg.d != "Error" && msg.d == "1001") {

                       //alert("return 1001")
                    }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        
    }

    
    
    
    
     function fngetteachercode(name) {
         debugger;
         $.ajax({
             type: "POST",
             url: "AssigneTeachertoDivision.aspx/Getteachercode",
             data: "{name: '" + name + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 //            if (parseInt(radio) == "1") {
                 if (msg.d.length > 0 || msg.d[0] != "") {
                     debugger;

                     $('#txtteachercode')[0].value = msg.d[0].ID;
                 }
                 //   }


             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                 });
                 return;
             }
         });
     }

    function fngetteachername() {
        debugger;
        $.ajax({
            type: "POST",
            url: "AssigneTeachertoDivision.aspx/Getteacher",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                //            if (parseInt(radio) == "1") {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclassteacher').children('option').remove();
                    $("#ddlclassteacher").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        //$("#ddlclassteacher").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        $("#ddlclassteacher").append("<option>" + msg.d[i].BatchCode + "</option>");



                    }
                 
                }
                //   }


            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }



    function fninsertBatch() {
        debugger;

    $('#btnsubmit').attr('disabled', 'disabled');
		var ListDetails =
		 [
		   $('#ddlbatch option:selected').val(), //0
		   $('#ddlclass option:selected')[0].value,
            $('#ddldivision option:selected').text(),
		   $('input[name=radiobutton]:checked').val(),
        $('#ddlclassteacher option:selected')[0].value, //4
         $('#txtteachercode')[0].value,
          $('#txtteacher')[0].value, //6
          $('#txtteachercode2')[0].value//7
           ];
		
		$('#btnsubmit').prop('disabled', 'disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax
		({
		    type: "POST",
		    data: jsonText,
		    url: "AssigneTeachertoDivision.aspx/InsertupdateBatchDetails",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "Error") {
		                switch (msg.d) {
		                    case "150":
		                        jAlert('Division details already exists.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#ddlbatch').focus();
		                        });
		                        break;
		                    case "100":
		                        jAlert('Division details inserted.', 'Information Message', function (r) {
		                            window.location.reload();
		                            //onblurcalculation();
		                        });
		                        break;
		                    case "50":
		                        jAlert('Division details updated.', 'Information Message', function (r) {
		                            window.location.reload();
		                        });
		                        break;
		                    case "456":
		                        jAlert('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division cannot be updated.\nAdmission had taken in that division', 'Information Message', function (r) {
		                        });
		                        break;
		                    case "10":
		                        jAlert('Division details already Existed.', 'Information Message', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                        });
		                        break;
		                    default:
		                        jAlert('Division details not updated.', 'Information Message', function (r) {
		                        });
		                        break;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting Division Details', 'Error Message', function (r) {
		                });
		                return;
		            }
		        }
		        else {
		            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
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

function getdetails() {
    debugger;
    $.ajax({
        type: "POST",
        url: "AssigneTeachertoDivision.aspx/getstudent1",
        data: "{batch: '" + $('input[name=Chknewupdate]:checked').val() + "'}",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            $("#autocompleteTable").show();
            $("#autocompleteTable").find("tbody").empty();
            var data = JSON.parse(msg.d);
            $.each(data, function (index, obj) {


                $("#autocompleteTable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='width: 10%;' align='left'>" + obj.class_name + "</td><td style='width: 10px;' align='center'>" + obj.division + "</td><td style='width: 10px;' align='left'>" + obj.AssigneTeacher + "</td><td style='width: 10px;' align='center'><a href='javascript:void(0);'  onclick=EditBranch('" + obj.class_id + "') class='btn btn-info btn-xs'>EDIT<span class='glyphicon glyphicon-edit'></span></a></td>  </tr>");
            });
        },
        error: function (msg) {
            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
            });
            return;

        }
    });
}

function EditBranch(class_id) {
    debugger;
    jConfirm('Edit Division?', 'Confirm Action', function (r) {
        if (r) {
            EditBranch2(class_id);
            $("#hiddenid")[0].value == class_id;
        }
    });
}

function EditBranch2(class_id) {
    $("#rbtUpdation").attr("checked", true);
    $("#btnsubmit").val('Update');
    EditBranch3(class_id);
}

function EditBranch3(class_id) {
    debugger;
    $.ajax({
        type: "POST",
        data: "{Id: '" + class_id + "'}",
        url: "AssigneTeachertoDivision.aspx/EditBranch2",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;

            if (msg.d.length > 0) {
                deleteRow("autocompleteTable");
                $("#table1").show();
                $("#teacherbox").show();
                $("#newt").html('Assigne New Class Teachers');
                $("#autocompleteTable").hide();
                AssignvalueTextBoxes(msg.d[0]);
            }


            // $("#hiddenid").val(JSON.parse(msg.d)[0].id);
        },
        error: function (msg) {
            console.log(msg);
        }
    });
}

function AssignvalueTextBoxes(item) {
    debugger;
    $('#table1').show();
  
    $('#ddlbatch').children('option').remove();
    $("#ddlbatch").append("<option>" + (item.Status) + "</option>");

    $('#ddlclass').children('option').remove();
    $("#ddlclass").append("<option>" + (item.GRNumber) + "</option>");

    $('#ddldivision').children('option').remove();
    $("#ddldivision").append("<option>" + (item.Division) + "</option>");

    $('#txtteacher')[0].value = item.GroupName;

    $('#txtteachercode2')[0].value = item.ParentName;

    fngetteachername();

//    $('#ddlclassteacher').children('option').remove();
//    $("#ddlclassteacher").append("<option>" + (item.GroupName) + "</option>");

    $("#tblbutton").show();

    
}

function OnRadioClick(ratio) {
    debugger;
    if (ratio.value == "1") {
        debugger;
        $("#tblbutton").show();
        $('#btnsubmit')[0].value = "Submit";
        $("#table1").show();
        $("#teacherbox").hide();
        
        $("#autocompleteTable").hide();
        deleteRow('autocompleteTable');
        //location.reload();
        $('#rbtnew').attr('checked', 'checked');
        $('#rbtexisting').prop('checked', null);      
        $("#autocompleteTable").hide();              
    }
    else {
        $("#table1").hide();
        $("#tblbutton").hide();
        
        $("#autocompleteTable").show();
        $('#btnsubmit').prop('disabled', null);
        getdetails();
       deleteRow('autocompleteTable');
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
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Assign Teacher To Division</span>--%>
     <div class="header" style=" color:White;padding-left:0px; ">
     <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" style="display:none;" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%></center>
    </div>

    <div class="header" style="background-color: #a5bcde; color: FloralWhite; display:none;">
    </div>
    <div class="form">
        <table id="table1" class="data-table" style="width: 100%;">
          
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 170px; text-align: left;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
          
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left"  style="width: 35%;">
                    <select id="ddlclass" style="width: 170px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
             
            </tr>
            <tr>
                <td  align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left"  style="width: 15%;">
                    <select id="ddldivision" style="width: 170px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               
                    <td id="newt"   align="right" style="width: 15%;">
                    Class Teachers
                </td>
                <td  style="width: 35%;">
                    <select id="ddlclassteacher" style="width: 170px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                 
                <td class="col-sm-2" style=" display:none;">
                     <input id="txtteachercode"  style="width: 170px;"  class="form-control input-sm" />
                </td>

                 <td class="col-sm-2" style=" display:none;">
                     <input id="txtteachercode2"  style="width: 170px;"  class="form-control input-sm" />
                </td>
                
              
               
                </tr>
                   <tr id="teacherbox">
                  <td class="col-sm-2"   align="right" style="width: 45%;">
                    Already Assigne Class Teachers
                </td>
                <td class="col-sm-2">
                
                    <input id="txtteacher"  style="width: 170px;"  class="form-control input-sm" />
            
                 </td>
                </tr>
                </table>
                  <table style="width:100%" id="tblbutton" class="table table-striped">
        <tr>
            <td colspan="4" align="center">
                <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
            </tr>
        </table>

          <table id="autocompleteTable" class="data-table" align="center" style="width: 99%; ">
        <thead>
               <tr>
                <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <%--<td style="width: 10px;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>--%>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="left">
                    <b>Standard</b>
                </td>
                <td class="Label" style="width: 8%;color:#2A11CB ;" align="center">
                    <b>Division</b>
                </td>
                <td class="Label" style="width: 25px;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>

                 <td class="Label" style="width: 10px;color:#2A11CB ;" align="center">
                    <b>Update</b>
                    </td>

            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
                </div>
</asp:Content>
