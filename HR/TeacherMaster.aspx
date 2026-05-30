<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="TeacherMaster.aspx.cs" Inherits="Master_TeacherMaster" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

  <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
       .ui-corner-all
        {
        	border-radius: 0px;
        	padding:0px;
        	margin:0px;
        }
      .style1
      {
          width: 100%;
      }
      .style2
      {
          width: 278px;
      }
      .style3
      {
          height: 31px;
          width: 278px;
      }
      .style4
      {
          font-size: 0.9em;
          color: #000000;
          font-weight: bold;
          font-family: Verdana;
          font-style: normal;
          line-height: normal;
          font-variant: normal;
          text-transform: none;
          height: 25px;
          width: 169px;
      }
      .style5
      {
          font-size: 0.9em;
          color: #000000;
          font-weight: bold;
          font-family: Verdana;
          font-style: normal;
          line-height: normal;
          font-variant: normal;
          text-transform: none;
          height: 31px;
          width: 169px;
      }
      .style6
      {
          font-size: 0.9em;
          color: #000000;
          font-weight: bold;
          font-family: Verdana;
          font-style: normal;
          line-height: normal;
          font-variant: normal;
          text-transform: none;
          width: 169px;
      }
    </style>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#trhide').hide();
        $('#trhide2').hide();
        $('#hidetd').hide();
        $('#hidetd1').hide();
        //    $('#hidediv').hide();
        $('#txtteachercode').hide();
        $('#txtdate').hide();
        $('#txtname').focus();
        //jAlert('Put Name , then keydown', 'Information Message', function (r) {
        //    $('#txtname').focus();
        //});
        //Add New Aru
        debugger;
        $('#rbtexisting').attr('checked', 'checked');
        $('#radio4').attr('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $('#table1').hide();       
        $('#btnsubmit').hide();
        $('#btnclear').hide();
        $('#btnexit').hide();
        $('#autocompletetable').show();
        $('#radiotype').show();        
        $('#trtearcherid').hide();
        fnGetExistingDetails("0");
        //End

        $('#txtname').bind('keyup', function (e) {
            debugger;

            if ($('#txtname')[0].value != "") {
                if ($('#txtname')[0].value.length >= 1) {
                    fnexistingdetails($('#txtname'));
                }
            }
        });

        $('#txtlastname').focus();
        $('#trtearcherid').show();
        //        $('#btnsubmit').hide();
        $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        //       $(("#txtdate")[0].value = fngetData();
        $('#txtteachercode').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtteachercode')[0].value == "") {
                    jAlert('Please enter value', 'Information Message', function (r) {
                        $('#txtteachercode').focus();
                    });
                    return;
                }

            }
        });
        $('#txtjoiningDate').datepicker({
            showOn: "button",
            buttonImage: "../Images/calendar.gif",
            buttonImageOnly: true,
            buttonText: "Select date",
            dateFormat: 'dd/mm/yy'
        });
        //        $("#txtjoiningDate")[0].value = fngetDate();
        $("#txtdate")[0].value = fngetDate();
        $("#txtjoiningDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('input:radio[name="radiobuttonType1"]').change(function () {
            deleteRow('autocompletetable');
            fnGetExistingDetails(0);
        });
        $('input:radio[name="radiobuttonType"]').change(function () {
            if ($(this).val() == '1') {
                $('#txtsubject').show();
                $('#lblsubject').show();
            }
            else if ($(this).val() == '2') {
                $('#txtsubject').hide();
                $('#lblsubject').hide();
            }
            else if ($(this).val() == '3') {
                $('#txtsubject').hide();
                $('#lblsubject').hide();
            }
        });
        $("#txtdob").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdob')[0].value = fngetDate();

        //    $("#txtjoiningDate")[0].value = fngetDate();
        //    $("#txtjoiningDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        $("#txtdob").click(function () {
            debugger;
            //---return validateDate($("#txtdob")[0].value, "#txtdate");
            return $("#txtdob").focus();
        });
        $("#txtdob").blur(function () {
            if ($("#txtdate")[0].value != "")
                return validateDate($("#txtdob")[0].value, "#txtdob");
            else
                $("#txtdob").focus();
        });

    });

    function validateDate(FromDate, FieldName) {
        if (FromDate != "") {
            var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
            if (filter.test(FromDate)) {
            }
            else {
                jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                    $(FieldName)[0].value = "";
                    $(FieldName).focus();
                });
            }
        }
    }

    function fninsertteacherdetails() {
        debugger;
    if ($('#txtname')[0].value == "") {
        jAlert('Please enter Staff name', 'Information Message', function(r) {
        $('#txtfirstname').focus();
        });
        return;
    }
//    if ($('#txtteacherlandline')[0].value == "") {
//        jAlert('Please enter landline number', 'Information Message', function(r) {
//        $('#txtteacherlandline').focus();
//        });
//        return;
//    }
//    if ($('#txtteachermobileno')[0].value == "") {
//        jAlert('Please enter mobile number', 'Information Message', function(r) {
//        $('#txtteachermobileno').focus();
//        });
//        return;
//    }
//    if($('input[name=radiobuttonType]:checked').val() == "1")
//    {
//        if ($('#txtsubject')[0].value == "") {
//            jAlert('Please enter Subject', 'Information Message', function(r) {
//            $('#txtsubject').focus();
//            });
//            return;
//        }
//        if ($('#txtteacheremailid')[0].value == "") {
//            jAlert('Please enter email id', 'Information Message', function(r) {
//            $('#txtteacheremailid').focus();
//            });
//            return;
//        }
//        if ($('#txtteacherqualification')[0].value == "") {
//            jAlert('Please enter qualification', 'Information Message', function(r) {
//            $('#txtteacherqualification').focus();
//            });
//            return;
//        }
//        if ($('#txtexperience')[0].value == "") {
//            jAlert('Please enter experience', 'Information Message', function(r) {
//            $('#txtexperience').focus();
//            });
//            return;
//        }
//    }
//    if ($('#txtaddress')[0].value == "") {
//        jAlert('Please enter address', 'Information Message', function(r) {
//        $('#txtaddress').focus();
//        });
//        return;
//    }
    
    if ($('#txtjoiningDate')[0].value == "") {
        jAlert('Please enter joining date', 'Information Message', function(r) {
        $('#txtjoiningDate').focus();
        });
        return;
    }

    if ($('#txtdob')[0].value == "") {
        jAlert('Please enter Date Of Birth', 'Information Message', function (r) {
            $('#txtdob').focus();
        });
        return;
    }
    
    var ListDetails = [
    $('#txtteachercode')[0].value,//0
    $('#txtname')[0].value,
    $('#txtdob')[0].value,//2
     $('#txtage')[0].value,
     $('#txtteacherlandline')[0].value,//4
     $('#txtteachermobileno')[0].value,
     $('#txtteacheremailid')[0].value,
     $('#txtaddress')[0].value,//7
     $('#txtteacherqualification')[0].value,
     $('#txtjoiningDate')[0].value,
     $('#txtexperience')[0].value,//10
     $('input[name=radiobuttongender]:checked').val(),
     $('input[name=radiobutton]:checked').val(),
     $('#hiddenteachercode')[0].value,//13
   
     $('#txtsubject')[0].value,
     $('#txtdate')[0].value,
     $('input[name=txtsubject]:checked').val(),
     $('#txtdocument')[0].value,
     $('#txtdes')[0].value,
     $('#txtapproved')[0].value

     ];
    var jsonText = JSON.stringify({ ilist: ListDetails });
    $.ajax({
        type: "POST",
        data: jsonText,
        url: "TeacherMaster.aspx/InsertupdateTeacherDetails",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function(msg) 
        {
            if (msg.d != "") 
            {
                if (msg.d != "Error") 
                {
                    if (msg.d != "null" && msg.d != null) 
                    {
                        if (msg.d == "150") 
                        {
                            jAlert('Staff details already exists.', 'Information Message', function(r) 
                            {
                                $('#btnsubmit').prop('disabled','disabled');
                                $('#txtfirstname').focus();
                                 window.location.reload();
                            });
                        }
                        else 
                        {
                            switch (msg.d) 
                            {
                                case "100":
                                    jAlert('Staff details inserted.', 'Information Message', function(r) 
                                    {
//                                        $('#txtteachercode')[0].value = msg.d;
                                           window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Staff details updated.', 'Information Message', function(r) {
                                        $('#txtfirstname').focus;
                                        window.location.reload();
                                    });
                                    break;
                                case "-1":
                                    jAlert('Staff details  not updated.', 'Information Message', function(r) {
                                        $('#txtfirstname').focus();
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                    }
                    
                    else {
                        jAlert('Error occured while inserting Staff details', 'Error Message', function(r) {
                            //$('#txtcode').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Staff details', 'Error Message', function(r) {
                        //$('#txtcode').focus();
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) { });
                return;
            }
        },
        error: function(msg) {
            jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
            });
            return;
        }
    });
    $("#btnsubmit").prop("disabled", "disabled");
}

//function OnRadioClick() {
//    if (ratio.value == "2") {
//        $("#autocompletetable").show();
//        $("#table1").hide();
//        $("#submit")[0].value = "Update";
//        fnGetExistingDetails("");
//    }
//    else {
//        $("#table1").show();
//        $("#autocompletetable").hide();
//        $("#submit")[0].value = "Submit";
//    }

//}
function fnCalculateAge(control) {
            var date = control.value;

            var d1 = date.search("d");
            var m1 = date.search("m");
            var y1 = date.search("y");
            if (date == "" || d1 >= 0 || m1 >= 0 || y1 >= 0) {
                $("#txtage")[0].value = "";
            }
            else {

                var myarray = date.split('/');
                var y = myarray[2];
                var m = myarray[1];
                var d = myarray[0];

                var now = new Date();
                var nowYear = now.getFullYear();
                var age = nowYear - y;
                $("#txtage")[0].value = age;
            }
        }
        function fnGetExistingDetails(Teacher_Code) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "TeacherMaster.aspx/GetExistingTeacherDetailsforaddtable",
                data: "{Teacher_Code:'" + Teacher_Code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        if (Teacher_Code == "0") {
                            deleteRow('autocompletetable');
                            $('#autocompletetable').show();
                            //                            $('#radiotype').show();
                            addTableRow('#autocompletetable', msg);
                            $('#autocompletetable').show();
                                                  //$('#btnsubmit').show();
//                           $('#btnclear').hide();
//                            $('#btnexit').hide();
                            $('#trtearcherid').show();
                            $('#date').show();
                          //  $('#txtdate').show();
                            $('#btnsubmit').prop('disabled', false);

                        }
                        else {
                            deleteRow('autocompletetable');
                            $('#btnsubmit').prop('disabled', false);
                            $('#autocompletetable').hide();
                            $('#radiotype').hide();
                            $('#btnsubmit')[0].value = "Update";
                            $('#btnclear').show();
                            $('#btnexit').show();
                             $('#btnsubmit').show();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtcode').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });

        }


        function PromptAlert() {
    jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r) {
        if (r) {
            fnDeleteAcadmicYear();
            //fndeleteClass(strClassID,strBatchID);
        }
    });
}
function fndelAcd() {
    PromptAlert();
}
function fnDeleteAcadmicYear(code) {
    $.ajax({
        type: "POST",
        url: "CompanyMaster.aspx/DeleteAcadmicYear",
        data: "{code:'" + code + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function(msg) {
            if (msg.d.length > 0) {
                if (code == "0") {
                    jAlert('acadmic year not deleted', 'Information Message', function(r) {
                        $('#txtcode').focus();
                        fnGetExistingDetails("0");
                    });
                }
                else {
                    jAlert('acadmic year deleted', 'Information Message', function(r) {
                        fnGetExistingDetails("0");
                        //fnGetExistingDetails("0");
                    });
                }
            }
            else {
                jAlert('Record not found', 'Information Message', function(r) {
                    $('#txtcode').focus();
                });
            }
        },
        error: function() {
            jAlert('Loading Error', 'Error Message', function(r) { });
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
                debugger;
                switch (i) {
                    case 0:
                        if (msg.d[z].Isselected == true)
                            tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                        else
                            tds += "<td style='width:5%;' align='center'>";
                        tds += count;
                        tds += "</td>";
                        break;
                    case 1:
                        if (msg.d[z].Isselected == true)
                            tds += "<td style='width:8%;font-weight:bold; color:Navy' align='center'>";
                        else
                            tds += "<td style='width:8%; 'align='left' >";
                        tds += msg.d[z].ID;
                        tds += "</td>";
                        if (msg.d[z].Isselected == true)
                            tds += "<td style='width:20%;font-weight:bold; color:Navy' align='center'>";
                        else
                            tds += "<td style='width:20%; 'align='left' >";
                        tds += msg.d[z].Name;
                        tds += "</td>";
                        break;
                    case 2:
                        if (msg.d[z].Isselected == true)
                            tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                        else
                            tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Date;
                        tds += "</td>";
                        break;
                    case 3:
                        if (msg.d[z].Isselected == true) {
                            tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                        }
                        else {
                            if ((msg.d[z].Quantity).toLowerCase() == "null") {
                                tds += "<td style='width:15%;' align='center' >";
                                tds += "-";
                            }
                            else {
                                tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].Quantity;
                            }
                        }
                        tds += "</td>";
                        break;
                    case 4:
                        if (msg.d[z].Isselected == true) {
                            tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
                        }
                        else {
                            if ((msg.d[z].FatherMobile).toLowerCase() == "null") {
                                tds += "<td style='width:15%;' align='center' >";
                                tds += "-";
                            }
                            else {
                                tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].FatherMobile;
                            }
                        }
                        tds += "</td>";
                        break;
                    case 5:
                        debugger;
                        tds += "<td style='width:10%;' align='center'>";
                        var Access = '<%= Session["Access"] %>';
                        //if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                            tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='table-edit'></a>Edit"
                        tds += "</td>";
                        break;
                    //                    case 7: 
                    //                        tds += "<td style='width:10%;' align='center'>"; 
                    //                        var username = '<%= Session["UserName"] %>' 
                    //                        var Access = '<%= Session["Access"] %>'; 
                    //                        if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") 
                    //                            tds += "<a href='#' onclick='fndelAcd(" + msg.d[z].ID + ")' class='table-delete'></a>" 
                    //                        else 
                    //                            tds += "<a href='#' class='table-delete'></a>" 
                    //                        tds += "</td>"; 
                    //                        break; 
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
function ShowmodaldialogueBox() 
	{
		$.ajax({
			type: "POST",
			data:"{}",
			url: "TeacherMaster.aspx/ViewFile",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function() 
			{
				window.open('../reports/ReportViewer.aspx?FileName=ListofStaff.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
			},
			error: function() 
			{
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnsubmit').attr('disabled', 'disabled');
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
        //alert(e);
    }
}
    function ValidateAlpha(evt)
        {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
             
            return false;
                return true;
        }
        
function AssignvalueTextBoxes(item) {

    $('#table1').show();
    $('#txtdes')[0].value = item.CreditPoint;
    $('#txtdes').attr('disabled', 'disabled');
    $('#txtdocument')[0].value = item.ColUserName;
    $('#txtdocument').attr('disabled', 'disabled');
    $('#txtapproved')[0].value = item.Access;
    $('#txtapproved').attr('disabled', 'disabled');
    $('#txtdob')[0].value = item.BirthDate;
    $('#txtdob').attr('disabled', 'disabled');
    $('#txtteacherlandline')[0].value = item.ColContactNo;
    $('#txtteacherlandline').attr('disabled', 'disabled');
    $('#txtage')[0].value = item.num;
    $('#txtage').attr('disabled', 'disabled');
    $('#hiddenteachercode')[0].value = item.ID;
    $('#hiddenteachercode').attr('disabled', 'disabled');
    $('#txtteachercode')[0].value = item.ID;
    $('#txtteachercode').attr('disabled', 'disabled');
    $('#txtname')[0].value = item.Name;

    if (parseInt(item.Gender) == 1)
        $('#rdomale').prop("checked", true);
    else
        $('#rdofemale').prop("checked", true);
   
    $('#txtteachermobileno')[0].value = item.FatherMobile;
     $('#txtteachermobileno').attr('disabled', 'disabled');
    if((item.Email).toLowerCase() == "null")
    $('#txtteacheremailid')[0].value="";
    else
    $('#txtteacheremailid')[0].value = item.Email;
     $('#txtteacheremailid').attr('disabled', 'disabled');
    $('#txtaddress')[0].value = item.Address;
     $('#txtaddress').attr('disabled', 'disabled');
    if((item.Quantity).toLowerCase() == "null")
    $('#txtteacherqualification')[0].value="";
    else
    $('#txtteacherqualification')[0].value = item.Quantity;
     $('#txtteacherqualification').attr('disabled', 'disabled');
    $('#txtjoiningDate')[0].value = item.Date;
     $('#txtjoiningDate').attr('disabled', 'disabled');
    if((item.Education).toLowerCase() == "null")
    $('#txtexperience')[0].value="";
    else
    $('#txtexperience')[0].value = item.Education;
     $('#txtexperience').attr('disabled', 'disabled');

   
//    $('#txtmiddlename')[0].value = item.FatherName;
//     $('#txtmiddlename').attr('disabled', 'disabled');
   $('#txtsubject').children('option').remove();
   $("#txtsubject").append("<option>" + (item.Paper2) + "</option>");
     $('#txtsubject').attr('disabled', 'disabled');
    $('#btnsubmit').show();
  
    $('#btnsubmit').show();
    if (parseInt(item.type) == 1)
    {
        $('#radio1').prop("checked", true);
        $('#txtsubject').show();
        $('#lblsubject').show();
    }
    else if(parseInt(item.type) == 2)
    {
        $('#radio2').prop("checked", true);
        $('#txtsubject').hide();
        $('#lblsubject').hide();
    }
    else if(parseInt(item.type) == 3)
    {
        $('#radio3').prop("checked", true);
        $('#txtsubject').hide();
        $('#lblsubject').hide();
    }
//    $('input[name=radiobuttonType]:checked').val(item.type);
   
       $('#txtfirstname').focus();
}

function fnName() {
    $.ajax({
        type: "post",
        url: "../MasterPage/Default.aspx/getemployeename",
        data: "{Name:'" + $('#txtname')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            $('#txtname').autocomplete({ source: msg.d,
                select: function (event, ui) {
                    var loc_array = ui.item.value.split('|');
                    $('#txtname')[0].value = LTrim(RTrim(loc_array[0]));
                    S('#txtname').bind('keydown', function (e) {
                        var key = e.which;
                        if (key == 13) {
                            e.preventDefault();
                            if ($('input[name=radiobutton]:checked').val() == "2") {
                                if ($('#txtname')[0].value != "") {
                                //write function
                                }
                            }

                        }

                    });

                }

            });
        },
        Error: function () {
        }
    });
}



function OnRadioClick(ratio) {
    debugger;
   if (ratio.value == "1") {
   //window.location.reload();
   }
    $('#hiddenteachercode')[0].value = "";
    $('#table1 input:text,textarea').each(function(index) {
        var textbox = $(this)[0];
        textbox.value = "";
    });
   
   // $('#btnsubmit').show();
     $('#radio1').prop("checked", true);
    $("#rdomale").prop("checked", true);
    var Access = '<%= Session["Access"] %>';
     if(Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
      
    
    deleteRow('autocompleteTable');
     if (ratio.value == "2") {
         debugger;
        $('#rbtexisting').attr('checked', 'checked');
        $('#radio4').attr('checked','checked');
        $('#rbtnew').prop('checked', null);
        $('#table1').hide();
        //        $('#btnsubmit').prop('disabled',false);
       

      
     // $('#btnsubmit')[0].value = "Update";
     $('#btnsubmit').hide();
     $('#btnclear').hide();
     $('#btnexit').hide();
        $('#autocompletetable').show(); 
        $('#radiotype').show();
//        $('#btnsubmit').show();
        $('#trtearcherid').hide();
        fnGetExistingDetails("0");
    }
     else {
         jAlert('Put Name , then keydown', 'Information Message', function (r) {
             $('#txtname').focus();
         });
        $('#btnsubmit')[0].value = "Submit";
         $('#rbtnew').attr('checked', 'checked');
         $('#radio4').attr('checked', 'checked');
         $('#rbtexisting').prop('checked', null);
         $('#table1').show();
         $('#btnsubmit').show();
         $('#btnclear').show();
         $('#btnexit').show();
         $('#autocompletetable').hide();
         $('#radiotype').show();
         $('#trtearcherid').hide();         
//        $('#btnsubmit')[0].value = "Update";
//           $('#btnsubmit').show();
//        $('#rbtnew').attr('checked', 'checked');
//        $('#rbtexisting').prop('checked', null);
//        $('#table1').show();
//        $('#txtteachercode')[0].value='00';
////        $('#ddlgender')[0].value="0";
//        $('#txtcode').attr('readonly', 'readonly');
//        $('#trtearcherid').hide();
//        $('#autocompletetable').hide();
//        $('#radiotype').hide();
//        $('#txtfirstname').focus();
    }
}

 function setUpperCase(textarea) {
        textarea.value = textarea.value.toUpperCase();
    }


    function fnexistingdetails(control) {
	    debugger;

	    $.ajax({
	        type: "POST",
	        url: "TeacherMaster.aspx/GetProfessorName1",
	        data: "{ProfessorName:'" + $('#txtname')[0].value + "'}",
	        contentType: "application/json; charset=utf-8",
	        dataType: "json",
	        success: function (msg) {
	            debugger;
	            $('#txtname').autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        debugger;
				        var viku1 = LTrim(RTrim(loc_array[0]));
				        viku1 = viku1.replace(/[\\]/gi, '');
				        var viku = LTrim(RTrim(loc_array[3]));
				        viku = viku.replace(/[\\]/gi, '');
				        $('#txtname')[0].value = viku1;
				        $('#txtaddress')[0].value = viku;
				        $("#txtsubject").append("<option selected='selected'>" + LTrim(RTrim(loc_array[7])) + "</option>");
				        $('#txtdob')[0].value = LTrim(RTrim(loc_array[8]));
				        $('#txtage')[0].value = LTrim(RTrim(loc_array[9]));
				        $('#txtteachermobileno')[0].value = LTrim(RTrim(loc_array[5]));
				        $('#txtteacheremailid')[0].value = LTrim(RTrim(loc_array[6]));
				        $('#txtteacherqualification')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#txtjoiningDate')[0].value = LTrim(RTrim(loc_array[10]));
				        $('#txtexperience')[0].value = LTrim(RTrim(loc_array[13]));
				        $('#txtteachercode')[0].value = LTrim(RTrim(loc_array[11]));
                         $('#txtdes')[0].value = LTrim(RTrim(loc_array[1]));
				        if (LTrim(RTrim(loc_array[12])) == "Male") {
				            $("#rdomale").prop("checked", true);
				        }
				        else {
				            $("#rdofemale").prop("checked", true);
				        }


				        return false;
				    }
				});
	        },
//	        error: function (msg) {
//	            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//	            });
//	            return;
//	        }
	    });
	}



</script>
<input type="hidden" id="hiddenteachercode" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
              HR >> Assign Staff To As Teacher </span>--%>
    <div class="header" id="hidediv"style="color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" style="display:none;" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%>
    </div>
    <div class="form">
        <table class="data-table" style="width:100%" id="table1">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr id="trtearcherid">
               <%-- <td  class="Label" align="right" style="height: 31px">
                    Code</td>--%>
                <td class="style2">
                    <input id="txtteachercode" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="inputText"  disabled="disabled" value="00" style="width: 77%;"/>
                </td>
           
          
           <%-- <td class="style4" id="date">
            Date:

            </td>--%>
             <%--<td  align="right" id="date">
            Date:

            </td>--%>
            <td>
            <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
            </td>
            </tr>
            <tr>
               
               <td class="Label" align="right" style="height: 31px">
                   Name&nbsp;
                </td>
                <td class="style2">
                &nbsp;<input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 77%;" /></td>
               <td class="Label" align="right" style="height: 31px">
                                        Address&nbsp;</td>
                  <td class="style2" >
                     <textarea id="txtaddress" rows="4" 
                         style="text-transform:uppercase; width: 265px;" disabled="disabled"></textarea>
                </td>
            </tr>
            
  
            <tr>
            <td class="Label" align="right" style="height: 31px">
                    Gender&nbsp;&nbsp;&nbsp; </td>
                <td class="style2">
                    <input type="radio" value="1" id="rdomale" checked="checked" name="radiobuttongender" / disabled="disabled">&nbsp;&nbsp;MALE&nbsp;&nbsp;<input
                        type="radio" value="2" id="rdofemale" name="radiobuttongender" />&nbsp;&nbsp;FEMALE
                </td>
                <td class="Label" align="right" style="height: 31px">
                                        Marital Status&nbsp;</td>
                <td style="width: 273px">

                   <%-- <input id="txtsubject" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="inputText" style="width: 211px" onKeyPress="return ValidateAlpha(event);"/>--%>
                        <select id="txtsubject" style="width: 219px;" disabled="disabled">
                        <option value="0">Select</option>
                        <option value="1">Married</option>
                        <option value="2">Unmarried</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 31px">
                    Date Of Birth&nbsp; </td>
                <td class="style3">
                    <input id="txtdob" onfocus="DoFocus(this);" onblur="fnCalculateAge(this);" 
                        class="inputText" style="width: 211px" disabled="disabled" />
                </td>
                  <td class="Label" align="right" style="height: 31px">
                                        Age</td>
                <td>
                    <input id="txtage" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 75px;"
                        readonly disabled="disabled"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 31px">
                    Mobile No &nbsp;
                </td>
                <td class="style2">
                    <input id="txtteachermobileno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" 
                    onkeydown="fnNumericvalidation(this);" style="width: 211px" maxlength="11" disabled="disabled"/>
                </td>
                 <td class="Label" align="right" style="height: 31px">
                    Designation &nbsp;
                </td>
                <td class="style2">
                    <input id="txtdes" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" 
                    onkeydown="fnNumericvalidation(this);" style="width: 211px" maxlength="11" disabled="disabled"/>
                </td>
            
                      <td id="hidetd" class="Label" align="right" style="height: 31px">
                                        Landline No</td>
                <td style="width: 346px" id="hidetd1">
                   <input id="txtteacherlandline" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" 
                   onkeydown="fnNumericvalidation(this);" maxlength="12" style="width: 211px" disabled="disabled"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 31px">
                                        EmailID &nbsp;
                </td>
                <td class="style2">
                    <input id="txtteacheremailid" disabled="disabled" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="inputText" style="width: 211px;text-transform: lowercase;" disabled="disabled"/>
                </td>
                 <td class="Label" align="right" style="height: 31px">
                                       Qualification</td>
                <td style="width: 346px">
                    <input id="txtteacherqualification" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" 
                        style="width: 211px;text-transform:uppercase;" disabled="disabled"/>
                </td>
            </tr>
            
           
            <tr>
            <td class="Label" align="right" style="height: 31px">
                                        Joining Date &nbsp;</td>
                <td class="style2">
                    <input id="txtjoiningDate" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 211px" disabled="disabled"/>
                </td>
                <td class="Label" align="right" style="height: 31px">
                                       Experience</td>
                <td style="width: 346px">
                    <input id="txtexperience" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" 
                        style="width:211px;text-transform:uppercase;height:24px;" disabled="disabled"/>
                </td>
            </tr>
            <tr id="trhide2">
           <td class="Label" align="right" style="height: 31px">
            Document&nbsp;
            </td>
               <td class="style2">
            <input id="txtdocument" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
            </td>
   <td class="Label" align="right" style="height: 31px">
                                       Post</td>
            <td>
             <input id="txtpost" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"  />
            </td>

            </tr>
              <tr id="trhide" >
           <td class="Label" align="right" style="height: 31px">
            ApprovedBy&nbsp;
            </td>
               <td class="style2">
            <input id="txtapproved" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
            </td>
            </tr>
            <tr>
            <td style="width: 225px"></td>
            </tr>
           </table> 
           <table id="radiotype" align="center" style="display:none;width:100%">

    
          
           </table>
          <table id="autocompletetable" class="data-table" style="display:none;width:100%" >
         <%-- <tr>
          <td rowspan="3"></td>
          </tr>--%>
          <tr>
          <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
             Sr.No.
          </td>
          <td style="width: 8%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
             Staff ID
          </td>
         <td style="width: 30%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
             Teacher Name
          </td>
         <td style="width: 15%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
            Joining Date
          </td>
           <td style="width: 20%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
            Qualification
          </td>
         <td style="width: 10%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
             Mobile No.
          </td>
         <td style="width: 5%;color:Blue; font-family:Book Antiqua;font-weight:bold;" align="center">
             Update
          </td>
          <%-- <td style="width: 5%;" align="center">
             Delete
          </td>--%>
          </tr>
          </table>
          <table align="center" class="style1">
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertteacherdetails();" />
                 <%--   <input class="button" id="btnsubmit" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
           </table>
    </div>
</asp:Content>

