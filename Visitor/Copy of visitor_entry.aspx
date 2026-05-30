<%@ Page Title="" Language="C#"  MasterPageFile="~/MasterPage/MasterPage.master"  AutoEventWireup="true" 
CodeFile="Copy of visitor_entry.aspx.cs" Inherits="Entry_visitor_entry" %>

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
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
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
        var elementName = $('.pageHead').val();
        $('#pageHead').text(elementName).attr("href", "../MENUS/VisitorMenu.aspx");
        $('#subHead').text('VISITOR ENTRY');

        $('#txtvisitortime').mask("99:99:99 am", { placeholder: "__:__:__ am" });
        $('#txtvisitorouttime').mask("99:99:99 am", { placeholder: "__:__:__ am" });
        $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        $('#txtdate')[0].value = fngetDate();

        $('#txtvisitortime')[0].value = fngettime();


        $("#txtdate").click(function () {
            return validateDate($("#txtdate")[0].value, "#txtdate");
        });
        $("#txtdate").blur(function () {

            if ($("#txtdate")[0].value != "")
                return validateDate($("#txtdate")[0].value, "#txtdate");
            else
                $("#txtdate").focus();
        });
        fnImagesave();


    });




    function OnRadioClick(control) {
        debugger;
        if (control.value == 2) {
            $('#table1').hide();
            $('#table2').show();
            fnGetExistingdetails("0");
            $('#btnsubmit')[0].value = "Update";


        }
        else {
            $('#img1').hide();
                $('#txtvisitorname')[0].value = "";
                $('#txtcontact')[0].value = "";
                $('#txtvisitorfrom')[0].value = "";
                $('#txtvisitormeet')[0].value = "";
                $('#txtregarding')[0].value = "";
                $('#txtvisitortime')[0].value = "";
                $('#txtcardid')[0].value = "";
                $('#txtremarks')[0].value = "";
                $('#HiddenPhoto')[0].value = "";
                $('#txtvisitorid')[0].value = "";
                $('#txtvisitorouttime')[0].value = "";
                $('#img1')[0].src = "../Images/boy_100x100.jpg"
                $('#table1').show();
                $('#btnsubmit').attr('disabled',null);
                $('#btnsubmit')[0].value = "Submit";
                $('#table2').hide();
                insertdata();
            }
     
    }


       function insertdata() {
           debugger;
           if ($('#txtvisitorname')[0].value == "") {
               jAlert('Please enter name', 'Information Message', function (r) {
                   $('#txtvisitorname').focus();

               });
               return;

           }
           if ($('#txtcontact')[0].value == "") {
               jAlert('Please enter contact number', 'Information Message', function (r) {
                   $('#txtcontact').focus();
               });
               return;
           }
           if ($('#txtvisitorfrom')[0].value == "") {
               jAlert('Please enter from where visitor came', 'Infromation Message', function (r) {
                   $('#txtvisitorfrom').focus();
               });
               return;
           }
           if ($('#txtvisitormeet')[0].value == "") {
               jAlert('Please enter to whome visitor meet', 'Information Message', function (r) {
                   $('#txtvisitormeet').focus();
               });
               return;
           }
           if ($('#txtregarding')[0].value == "") {
               jAlert('Please enter the purpose of visiting', 'Information Message', function (r) {
                   $('#txtregarding').focus();
               });
               return;
           }
           if ($('#txtvisitortime')[0].value == "") {
               jAlert('Please enter the visiting time', 'Infromation Message', function (r) {
                   $('#txtvisitortime').focus();
               });
               return;
           }
           if ($('#txtremarks')[0].value == "") {

               jAlert('Please enter remark', 'Information Message', function (r) {
                   $('#txtremarks').focus();
               });
               return;

           }
           if ($('#txtcardid')[0].value == "") {

               jAlert('Please enter card nnumber', 'Information Message', function (r) {
                   $('#txtcardid').focus();
               });
               return;
           }
           if ($('#HiddenPhoto')[0].value == "") {
               jAlert('Please select Image', 'Information Message', function (r) {
                   
               });
               return;
           }
           var ListDeatils = [
    $('input[name=radiobutton]:checked').val(),  //0
    $('#txtdate')[0].value,    //1
    $('#txtvisitorname')[0].value,  //2
    $('#txtcontact')[0].value,  //3
    $('#txtvisitorfrom')[0].value,  //4
    $('#txtvisitormeet')[0].value,  //5
    $('#txtregarding')[0].value,  //6
    $('#txtcardid')[0].value,   //7
    $('#txtremarks')[0].value,   //8
    $('#txtvisitortime')[0].value,   //9
    $('#txtvisitorouttime')[0].value,   //10
    $('#txtvisitorid')[0].value,   //11
   $('#HiddenPhoto')[0].value,   //12

           ];

           var jsonText = JSON.stringify({ ilist: ListDeatils });
           debugger;
           $.ajax({
               type: "POST",
               url: "AdmissionEnquiry.aspx/insertdetails",
               contentType: "application/json; charset=utf-8",
               data: jsonText,
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d != "") {
                       debugger;
                       if (msg.d != "ERROR") {
                           debugger;

                           if (msg.d == "100") {

                               jAlert('Update Sucessfully', 'Information Message', function (r) {

                               });

                           }
                           else {
                               jAlert('Records Saved Sucessfully', 'Information Message', function (r) {
                                   $('#btnsubmit').attr('disabled', 'disabled');
                               });

                           }


                       }
                   }


               },
               Error: function (msg) {
                   jAlert('ERROR', 'Error Message', function (r) {
                   });

               }
           });
       }
       function fnImagesave() {
           var button = $('#img1'), interval;

           $.ajax_upload(button, {
               action: 'FileHandler.ashx',
               name: 'myfile',
               onSubmit: function (file, ext) {
               },
               onComplete: function (file, response) {
                   button.removeClass('hover');
                   var arrydata = response.split("_");
                   var arrydata1 = arrydata[1].split("<");
                   var filename = arrydata1[0];
                   window.clearInterval(interval);

                   $('#img1').show();
                   $('#img1')[0].src = "../Images/Student/" + filename;
                   $('#HiddenPhoto')[0].value = "../Images/Student/" + filename;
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
                        tds = "<tr class='odd' style=background-color:#E5E4E2;>";
                    else
                        tds = "<tr class='even' style=background-color:#FFFFFF>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='left'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                           
                            case 2:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;' align='left'>";
                                tds += msg.d[z].EnquiryFor;
                                tds += "</td>";
                                break;
                            
                          // case 7:
//                                tds += "<td style='width:5%;'align='center' >";
//                                var Access = '<%= Session["Access"] %>';
//                                var username = '<%= Session["UserName"] %>'

//                                if ($('input[name=radiobutton]:checked').val() == "2") {
//                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

//                                        tds += "<a href='#' onclick='fnGetExistingdetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            case 5:
                            tds += "<td style='width:5%; 'align='center' >";
                            var Access = '<%= Session["Access"] %>';
                            tds += "<a href='#' onclick='fnGetExistingdetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#table1').show();
            $('#txtdate')[0].value = item.Date;
            $('#txtvisitorname')[0].value = item.Name;
            $('#txtcontact')[0].value = item.ContactNo;
            $('#txtvisitorfrom')[0].value = item.LocalAddress;
            $('#txtregarding')[0].value = item.Publication;
            $('#txtvisitormeet')[0].value = item.BranchName;
            $('#txtcardid')[0].value = item.ColAddress;
            $('#txtremarks')[0].value = item.Remarks;
            $('#txtvisitortime')[0].value = item.StartTime;
            $('#txtvisitorouttime')[0].value = item.EndTime;
            $('#txtvisitorid')[0].value = item.ID;
            $('#img1').show();
            $('#img1')[0].src = item.Imagepath;
            $('#HiddenPhoto')[0].value = item.Imagepath;
//            $('#img1')[0].src = "../Images/boy_100x100.jpg"

        
        }

                            

        function fnGetExistingdetails(code) {
            debugger;
            $.ajax({
		    type: "POST",
		    url: "visitor_entry.aspx/GetExistingDetails",
		    data: "{code:'" + code + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            if (code == "0") {
		                deleteRow('table2');
		                $('#table2').show();
		                addTableRow('#table2', msg);
		                $('#table2').show();
		            }
		            else {
		                deleteRow('table2');
		                $('#table2').hide();
		                AssignvalueTextBoxes(msg.d[0]);
		            }
		        }
		        else {
		            jAlert('Record not found', 'Information Message', function (r) {  });
		        }
		    },
		    error: function () {
		        jAlert('Loading Error', 'Error Message', function (r) { });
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

    function fndisplay() {
        debugger;
        $.ajax({
            type: "post",
            url: "visitor_entry.aspx/viewfile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../Reports/ReportViewer.aspx?FileName=visitor_entry.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
            },
            error: function (msg) {

            }

        });

    }

</script>
  <input type="hidden" value="VISITOR" class="pageHead" />
<input type="hidden" id="HiddenCode" enableviewstate="true" />
<input type="hidden" id="HiddenPhoto" enableviewstate="true" />
 <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Visitor>>Visitor Entry</span>--%>
 <table style="width: 70%;" class="table table-bordered" id="table3" align="center"border="0">
        <tr>
         <td colspan="4" align="center">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />ADDITION &nbsp;&nbsp;
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
                </tr>
                </table>

   <div class="form">
        <table id="table1" class="table table-condensed table-bordered" style="width: 70%; margin: 0px auto" align="center">
            <tr>
                <td class="Label" align="right" colspan="1">
                    Date
                </td>
                <td>
                    <input id="txtdate" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" style="width:150px" />
                    </td>
                                                                                              
                    </tr>
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Name
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    </td>
                    <td>
                    <input type="text" id="txtvisitorname" class="form-control input-sm inputText" style="width:60%" />
                    </td>
                    
                    </tr>
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Contact No.
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    
                    </td>
                    <td>
                    <input type="text" id="txtcontact" class="form-control input-sm inputText" style="width:50%"
                    maxlength="10" onkeydown="fnNumericvalidation(this);" onfocus="DoFocus(this);"  onblur="DoBlur(this);" />
                    </td>
                    </tr>
                   
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Enquiry For
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    </td>
                    <td>
                        <textarea id="txtregarding" cols="20" rows="2" style="width:50%" class="form-control input-sm inputText"></textarea>
                    </td>
                   
                 
                    </tr>
                   <tr>
                   <td colspan="4" align="center">
                   <input class="btn btn-primary btn-sm" id="btnsubmit" value="SUBMIT" type="button" onclick="insertdata();"/>
                   <input  class="btn btn-primary btn-sm"  id="btnprint" value="PRINT" type="button" onclick="fndisplay();"/>
                   <input  class="btn btn-primary btn-sm"  id="btnclear" value="CLEAR" type="button" onclick="window.location='../Visitor/Visitor_entry.aspx'"/>
                   <input  class="btn btn-primary btn-sm"  id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                   </td>
                   </tr>
</table>
<table id="table2" class="table table-condensed table-bordered data-table" style="width: 100%; display: none;">
    <tr>
        <td style="width:5%; font-weight: 900;color: blue;">
           Sr.No.
        </td>
        <td style="width:10%; font-weight: 900;color: blue;">
        Date
        </td>
        <td style="width:20%; font-weight: 900;color: blue;">
        Name
        </td>
        <td style="width:20%; font-weight: 900;color: blue;">
        Contact No.
        </td>
        <td style="width:15%; font-weight: 900;color: blue;">
        Enquiry For
        </td>
            <td style="width:5%; font-weight: 900;color: blue;">
        Update
        </td>
     </tr>
        </table>
</div>
</asp:Content>

