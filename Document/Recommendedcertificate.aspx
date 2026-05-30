<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Recommendedcertificate.aspx.cs" Inherits="Document_Recommendedcertificate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
    
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
   
<script type="text/javascript">

    $(document).ready(function () {
        $('#wait').hide();
        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
        $('#ddlbatch').focus();
        fngetbatchcode("3");

        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {

                fngetStandard($('#ddlbatch option:selected').text());

            }
        });
        $('#ddlclass').bind("change", function () {
            debugger;
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });
        $('#txtapplicant').bind('keyup', function (e) {

            if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                fngetStudentCode($('#txtapplicant')[0].value);
            }
        });

        fnGetUniformType();

    });
    function fngetStudentCode(control) {
        $.ajax({
            type: "POST",
            //                url: "../MasterPage/Default.aspx/GetStudentCode",
            //                data: "{isCondition:1}",
            url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
            data: "{isCondition:4,surname:'" + control + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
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
    function fnclear() {
        fngetbatchcode("3");
        $('#hiddenBatchID')[0].value = "";
        $('#btnsubmit').attr('disabled', false);
        $('#ddlclass').get(0).options.length = 0
        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
        $('#ddldivision').val("0");
        $('#txtapplicant')[0].value = "YYY";
        $('#ddlbatch').focus();
        $('#txtname')[0].value = "";
        $('#table2').hide();
        $('#uniform').hide();
    }

    function getstudent() {
        $('#wait').show();
        debugger;
//        if ($('#ddlbatch option:selected').val() == "0") {
//            jAlert('Please select batch', 'Infromation Message', function (r) {

//            });
//            return;
//        }
//        if ($('#ddlclass option:selected').val() == "0") {
//            jAlert('Please select class', 'Information Message', function (r) {

//            });
//            return;
//        }
        $.ajax({
            type: "POST",
            data: "{Batch:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',applicant:'" + $('#txtapplicant')[0].value + "'}",
            url: "Recommendedcertificate.aspx/GetDeatils",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != null) {
                    if (msg.d.length > 0) {
                        deleteRow('table2');
                        $('#table2').show();
                        $('#uniform').show();
             
                        $('#ddluniformtype').val("0");
                        $('#ddluniformtype2').val("0");
                        $('#ddluniformsize').val("0");
                        $('#ddluniformsize2').val("0");
                        addTableRow('#table2', msg);
                        $('#wait').hide();
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record not found', 'Information Message', function (r) {
                         
                        });
                        return;
                    }
                }
                else {
                    $('#wait').hide();
                    jAlert('Record not found', 'Information Message', function (r) {
                       
                    });
                    return;
                }

            },
            error: function (msg) { $('#wait').hide(); }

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
                            tds += "<td style='width:5%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;' align='center'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += "<a href='#' onclick='fndownload(" + msg.d[z].StudentCode + ");' class='glyphicon glyphicon-download' title='Download File'></a>"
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

    function fndownload(studentcode) {
        debugger;
                if ($('#total')[0].value=="") {
                    jAlert('Please select uniform type', 'Information Message', function (r) {
                        $('#ddluniformtype').focus();
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    data: "{applicant:'" + studentcode + "', total:'" + $('#total')[0].value + "'}",
                    url: "Recommendedcertificate.aspx/Createcertificate",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "success") {
                                debugger;
                                jAlert('File Created.', 'Information Message', function (r) {
                                    window.open('../reports/ReportViewer.aspx?FileName=RecommendedCertificate.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                });

                            }
                            else {
                                jAlert('Error while creating file.', 'Information Message', function (r) {

                                });
                            }
                        }
                        else {

                            jAlert('Error while creating file.', 'Information Message', function (r) {

                            });
                        }



                    },
                    error: function (msg) {
                        jAlert('Error', 'Error Message', function (r) {

                        });

                    }
                });
    }
    function fnGetUniformType(selectval) {
        debugger;
        var val = 0;
        $.ajax
		({
		    type: "POST",
		    url: "Recommendedcertificate.aspx/GetUniformType",
		    data: "{}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            debugger;
		            $('#ddluniformtype').get(0).options.length = 0
		            $('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformtype').get(0).options[$('#ddluniformtype').get(0).options.length] = new Option(item.UniformType, item.ID);
		            });
		            $('#ddluniformtype').bind("change", function () {
		                if ($(this).val() != "0") {
		                    fnGetSize(selectval, val);
		                }
		            });
		            $('#ddluniformtype').val(selectval);
		            //2
		            $('#ddluniformtype2').get(0).options.length = 0
		            $('#ddluniformtype2').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformtype2').get(0).options[$('#ddluniformtype2').get(0).options.length] = new Option(item.UniformType, item.ID);
		            });
		            $('#ddluniformtype2').bind("change", function () {
		                if ($('#ddluniformtype').val() == "0") {
		                    jAlert('Please select form Type1', 'Information Message', function (r) {
		                        $('#ddluniformtype').focus(); $('#ddluniformtype2').val("0");
		                    });
		                    return;
		                }
		                else if ($(this).val() != "0") {
		                    fnGetSize2(selectval, val);
		                }
		            });
		            $('#ddluniformtype2').val(selectval);
		        }
		        else {
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error3 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformtype').focus();
		        });
		        return;
		    }
		});
}
function OnDropdownChange(control) {
    if (control.value != "0") {
        if (control.id == "ddluniformtype" || control.id == "ddluniformtype2") {


            if (control.id == "ddluniformtype2") {
                if ($('#ddluniformtype').val() == "0") {
                    jAlert('Please select form Type1', 'Information Message', function (r) {
                        $('#ddluniformtype').focus();
                        $('#ddluniformtype2').val("0");
                    });
                    return;
                }
            }
            if (control.id == "ddluniformtype") {
                fnGetSize();

            }

        }
        else {
            if ($('#ddluniformtype')[0].value == "0") {
                $('#txtuniformfee')[0].value = "0.00";

            }

        }
    }
}
function fnGetuniformfees() {
   
    debugger;
    $.ajax
		({
		    type: "POST",
		    url: "Recommendedcertificate.aspx/GetUniformFees",
		    data: "{Uniformtype:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddluniformsize option:selected').text() + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d == "0" || msg.d == "0.00") {
		            jAlert('Record Not Found. Please create uniform master.', 'Error Message', function (r) {
		                $('#txtuniformfee')[0].value = "0.00";
		            });
		            return;
		        }
		        else {
		            $('#txtuniformfee')[0].value = msg.d;
		            $('#txtuniformfee')[0].value = $('#txtuniformfee')[0].value + ".00";

		        }
		    },
		    error: function () {
		    }
		});
}
function fnGetSize2(selectvals, val) {
    debugger;
      $.ajax
		({
		    type: "POST",
		    url: "Recommendedcertificate.aspx/GetSize",
		    data: "{UniformTypeID:'" + $('#ddluniformtype2 option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddluniformsize2').get(0).options.length = 0
		            $('#ddluniformsize2').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformsize2').get(0).options[$('#ddluniformsize2').get(0).options.length] = new Option(item.size, item.size);
		            });
		            $('#ddluniformsize2').bind("change", function () {
		                if ($(this).val() != "0") {
		                    //		                    GetUniformAlert();
		                    fnGetuniformfees2();
		                }
		            });
		            $('#ddluniformsize2').val(selectvals);
		        }
		        else {

		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error1 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformsize2').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetSize(selectvals, val) {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "Recommendedcertificate.aspx/GetSize",
		    data: "{UniformTypeID:'" + $('#ddluniformtype option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            debugger;
		            $('#ddluniformsize').get(0).options.length = 0
		            $('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddluniformsize').get(0).options[$('#ddluniformsize').get(0).options.length] = new Option(item.size, item.size);
		            });
		            $('#ddluniformsize').bind("change", function () {
		                if ($(this).val() != "0") {

		                    fnGetuniformfees();
		                }
		            });
		            $('#ddluniformsize').val(selectvals);
		        }
		        else {

		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error2 ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformsize').focus();
		        });
		        return;
		    }
		});
}
function fnGetuniformfees2() {
    debugger;
    $.ajax
		({
		    type: "POST",
		    url: "Recommendedcertificate.aspx/GetUniformFees",
		    data: "{Uniformtype:'" + $('#ddluniformtype2 option:selected').val() + "',size:'" + $('#ddluniformsize2 option:selected').text() + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d == "0" || msg.d == "0.00") {
		            jAlert('Record Not Found. Please create uniform master.', 'Error Message', function (r) {
		                $('#txtuniformfee2')[0].value = "0.00";
		            });
		            return;
		        }
		        else {
		            $('#txtuniformfee2')[0].value = msg.d;
		            $('#txtuniformfee2')[0].value = $('#txtuniformfee2')[0].value + ".00";

		        }
		    },
		    error: function () {
		    }
		});
}


function onblurCalculation() {
    if ($('#txtuniformfee')[0].value == "" || $('#txtuniformfee')[0].value == "0" || $('#txtuniformfee')[0].value == "0.00") {
        $('#total')[0].value == "0.00";
    }
    if ($('#txtuniformfee2')[0].value == "" || $('#txtuniformfee2')[0].value == "0" || $('#txtuniformfee2')[0].value == "0.00") {
        $('#total')[0].value == "0.00";
    }

    else {
        $('#total')[0].value = parseFloat($('#txtuniformfee')[0].value) + parseFloat($('#txtuniformfee2')[0].value);
        $('#total')[0].value = $('#total')[0].value + ".00";
    }

}
</script>
  <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      Documents >> Recommended Certificate</span>
               <div class="header" style="padding-left: 38%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="Recommendedcertificate.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" checked="checked" onclick="window.open('Recommendedcertificate.aspx','_self');" />&nbsp;&nbsp;Issue Recommended
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                        <a href="RecommendedReport.aspx">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('RecommendedReport.aspx','_self');" />&nbsp;&nbsp;Recommended Report
                       &nbsp;&nbsp;</a>
                </td>
            </tr>
        </table>
        </div>
        <div class="form">
        <table id="table1" class="table table-bordered table-condensed" width="100%">
        <tr>
        <td class="Label" align="right" >Date&nbsp;&nbsp;</td>
        <td colspan="5" >
        <input id="txtdate" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" style="width: 150px;"/>
        </td>
        </tr>
        <tr>
        <td class="Label" align="right">Section&nbsp;&nbsp;</td>
      <td colspan="5">
      <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
      </td>
        </tr>
        <tr>
        <td class="Label" align="right">Standard&nbsp;&nbsp
        </td>
              <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               </tr>
                <tr>
                  <td class="Label" align="right">Division&nbsp;&nbsp;</td>
             <td class="Label" align="left" colspan="3">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
        </tr>
<%--        <tr>
        <td class="Label" align="right" style="width: 44%;">Division&nbsp;&nbsp;</td>
             <td class="Label" align="left" colspan="3">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
        </tr>--%>
        <tr>
        <td class="Label" align="right" >Student Code&nbsp;&nbsp</td>
             <td colspan="2" >
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" class="inputText" style="width: 150px" />
                </td>
                   <td id="txtname" align="left" colspan="3" style="height: 31px">
                </td>
        
      </tr>
      
 </table>
      </div>
      <div id="uniform" style="display:none">
      <table  class="table table-bordered table-condensed"style="width:100%;">            
        <tr>
       <td class="Label"colspan="1" align="right" >Uniform Type 1&nbsp;&nbsp
        </td>
     <td>
                                    <select  id="ddluniformtype" onchange="OnDropdownChange(this);"  style="width: 150px;"
                                        class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                                 <td class="Label" align="right" >Uniform Type 2&nbsp;&nbsp
        </td>
      <td>
                                    <select  id="ddluniformtype2" onchange="OnDropdownChange(this);"  style="width: 150px;"
                                        class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                             <td class="Label" colspan="1" align="right" >Total&nbsp;&nbsp
        </td>
        <td>
         <input id="total" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="form-control input-sm" style="width: 150px" disabled="disabled"/>
                        </td>
        </tr>
        <tr>
      <td class="Label" align="right" >Size&nbsp;&nbsp
        </td>
        <td>
        <select style="width: 150px;" id="ddluniformsize" class="form-control input-sm" onblur="onblurCalculation(this);">
                                        <option value="0">Select</option>
                                    </select>
        </td>
           <td class="Label" align="right">Size&nbsp;&nbsp</td>
        <td colspan="3">
        <select style="width: 150px;" id="ddluniformsize2" class="form-control input-sm"
                                        onblur="onblurCalculation(this);">
                                        <option value="0">Select</option>
                                    </select>
        </td>
        </tr>
        <tr>
              <td class="Label" align="right" >Fees&nbsp;&nbsp
        </td>
        <td>
        <input id="txtuniformfee" style="width: 150px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
        </td>
                <td class="Label" align="right" >Fees&nbsp;&nbsp
        </td>
        <td colspan="3">
        <input id="txtuniformfee2" style="width: 150px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" />
        </td>
        </tr>
        </table>

      </div>
 <div>
 <table class="table table-bordered table-condensed"style="width:100%;" align="center">
    <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="getstudent();" />
                 
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="fnclear();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        
        </table>
        </div>
        <table id="table2" class="table table-bordered table-condensed"style="width:80%; display:none;" align="center">
        <tr>
        <td class="Label" style="text-align:center">
        Sr.No.
        </td>
        <td class="Label" style="text-align:center">Student Code</td>
        <td class="Label" style="text-align:center">Name</td>
        <td class="Label" style="text-align:center">Standard-Div</td>
        <td class="Label" style="text-align:center">Roll Number</td>
        <td class="Label" style="text-align:center">Download</td>
        </tr>
        
        </table>
          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
   
</asp:Content>

