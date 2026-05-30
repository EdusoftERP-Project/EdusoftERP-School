<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryStatus.aspx.cs" Inherits="ENQUIRY_EnquiryStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        fninsert();
        $('#autocompleteTablePending').show();
    });

    function OnRadioClick(radio)
    {

        if (radio.value == "1") 
        {
            $('#autocompleteTablePending').show();
            fninsert();
        }
        else if (radio.value == "2")
        {
            $('#autocompleteTablePending').show();
            fninsert();
        }
        else if (radio.value == "0")
        {
            $('#autocompleteTablePending').show();
            fninsert();
        }
    
    }

       function fninsert() {
           debugger;
           deleteRow('autocompleteTablePending');
       $.ajax
		({
		    type: "POST",
		    data: "{AdmissionConfirm:'" + $('input[name=rbtnew]:checked').val() + "'}",
		    url: "EnquiryStatus.aspx/DisplayStudentStatus",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            if (msg.d.length != null) {
		                //if (msg.d[0].Confirm == "Yes") {

		                //    deleteRow('autocompleteTableConfirm');
		                //    $('#autocompleteTableConfirm').show();
		                //    addTableRow('#autocompleteTableConfirm', msg);                            
                  //          $('#btndisplay').prop('disabled', null);
		                //}
		                //else {
		                //    deleteRow('autocompleteTablePending');
		                //    $('#autocompleteTablePending').show();
                  //          addTableRowPending('#autocompleteTablePending', msg)
                  //          $('#btndisplay').prop('disabled', null);
		                //}

                        
                        $('#autocompleteTablePending').show();
                        addTableRowPending('#autocompleteTablePending', msg)
                        $('#btndisplay').prop('disabled', null);
		            }
		            else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#btndisplay').prop('disabled', 'disabled');});
		            }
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


    function ShowmodaldialogueBox() {
        debugger;

        $.ajax({
            type: "POST",
            url: "EnquiryStatus.aspx/ViewFile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            data: "{AdmissionConfirm:'" + $('input[name=rbtnew]:checked').val() + "'}",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=EnquiryStudentList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function () {
                $('#btnview').attr('disabled', 'disabled');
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
                    switch (i) {
                        case 0:
                            tds += "<td style='width:2%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].EnqDate;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].Enqid;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].EnyStuName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].Stdand;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].StuDob;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ParentName;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Reference;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;

//                        case 7:
//                            tds += "<td style='width:15%;' align='left'>";
//                            tds += msg.d[z].StuAddmissionConfirm;
//                            tds += "</td>";
//                            break;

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


    function addTableRowPending(jQtable, msg) {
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
                    switch (i) {
                        case 0:
                            tds += "<td style='width:2%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].EnqDate;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].Enqid;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].EnyStuName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].Stdand;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].ParentName;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:8%;' align='left'><span style='font-weight:bold; color:" +
                                (msg.d[z].Confirm == "Admission" ? "green" : msg.d[z].Confirm == "Rejected" ? "red" : "blue") +";'>" + msg.d[z].Confirm + "</span></td>";
                            break;

                       case 8: 
                           tds += "<td style='width:12%;' align='left'>";
                            tds += msg.d[z].Reference;
                           tds += "</td>"; 
                            break;
                        case 9:
                            tds += "<td style='width:25%;' align='left'>";
                            tds += msg.d[z].StuComment;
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








</script>
<div id="breadcrumb">
      <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Enquiry >> Enquiry Status Reports</span>--%>
        <div class="header" style="color: FloralWhite;padding-left:0px;">
        <center>
            <input type="radio" value="1" id="txtconfirm" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;CONFIRM&nbsp;&nbsp;
            <input type="radio" value="2" id="txtrejected" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;REJECTED&nbsp;&nbsp;
            <input type="radio" value="0" id="txtPending" class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;PENDING</center>
        </div>
    </div>&nbsp;&nbsp;&nbsp;
    <table width="100%" id="table1" class="table table-striped table-condensed">
     <tr>
                        <td  align="center">
                                        <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();"  />
                            <input class="btn btn-success" id="btndisplay" disabled="disabled" value="Display" type="button"  onclick="ShowmodaldialogueBox();" />
                                        <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                                        <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                                        
                                       
                       </td>
                
                
                </tr>
              

    </table>

     <%--<table style="width: 100%; display:none;" class="table table-bordered" id="autocompleteTableConfirm" align="center" border="0">
     <thead>
            <tr style=" font-weight:bold; color:Blue;">
                <td style="width: 2%;">
                    Sr.No
                </td>
                <td style="width: 8%;">
                   Date
                </td>
                <td style="width: 8%;">
                   Enquiry No
                </td>
                <td style="width: 21%;">
                    Name
                </td>
                <td style="width: 8%;">
                 Class/Standard
                </td>
                <td style="width: 8%;">
                   Date of Birth
                </td>
                 <td style="width: 15%;">
                   Parents Name
                </td>
                 <td style="width: 8%;">
                Reference
                </td> 
                 <td style="width: 8%;">
                 Contact No
                </td>
                               
            </tr>
        </thead>
        <tbody>
        </tbody>

    </table>--%>
    <table style="width: 100%; display:none;" class="table table-bordered" id="autocompleteTablePending" align="center" border="0">
       <thead>
            <tr style=" font-weight:bold; color:Blue;">
                <td style="width: 2%;">
                    Sr.No
                </td>
                <td style="width: 8%;">
                   Date
                </td>
                <td style="width: 8%;">
                   Enquiry No
                </td>
                <td style="width: 10%;">
                    Name
                </td>
                <td style="width: 10%;">
                 Class/Standard
                </td>
                <td style="width: 10%;">
                   Parents Name
                </td>
                 <td style="width: 8%;">
                   Contact No
                </td>
                 <td style="width: 8%;">
                 Status
                </td>
                <td style="width: 12%;">
                Reference
                </td>
                 <td style="width: 25%;">
                Feedback
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>

    </table>



</asp:Content>

