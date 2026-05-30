<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ChequeBounce.aspx.cs" Inherits="Entry_ChequeBounce"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $("#txtdate")[0].innerHTML = fngetDate();
            //onclickMenu(1);

            //change disabeled if full rigths user not login.
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);

//            $('#txtchequeno').bind('keydown', function (e) {
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    if ($('#txtchequeno')[0].value != "") {
//                        fngetdata($('input[name=radiobutton]:checked').val());
//                    }
//                }
//            });
//            $('#txtchequeno').bind('keydown', function (e) {
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    if ($('#txtchequeno')[0].value != "6") {
//                        checkLength($('#txtchequeno'));
//                    }
//                }
//            });
            $("#txtchequeno").blur(function () {
                if ($("#txtchequeno")[0].value != "") {
                }
            });

            $('#txtchequeno').focus();
            $('#txtbankname').bind('keyup', function (e) {
                if ($('#txtbankname')[0].value.length >= 1) {
                    fngetbankname($('#txtbankname'));
                }
            });
            $('#txtchequeno').bind('keyup', function (e) {
                if ($('#txtchequeno')[0].value.length >= 1) {
                    fngetcheque($('#txtchequeno'));
                }
            });
        });

//        function fngetbankname(ratio) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                url: "AdmissionEntry.aspx/getbankname",
//                data: "{bankname:'" + $('#txtbankname')[0].value + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $('#txtbankname').autocomplete({
//                        source: msg.d,
//                        selectFirst: true,
//                        select: function (event, ui) {
//                            debugger;
//                            var loc_array = ui.item.value.split('|');
//                            $('#txtbankname')[0].value = LTrim(RTrim(loc_array[1]));
//                            return false;
//                        }


//                    });
//                },

//                erroe: function (msg) { }
//            });
//        }
//   
        //
        function fngetcheque(chk) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{cheque:'" + $(chk)[0].value + "'}",
                url: "ChequeBounce.aspx/GetCheque",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#txtchequeno').autocomplete({
                            source: msg.d,
                            selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtchequeno')[0].value = LTrim(RTrim(loc_array[0]));
                                var name = LTrim(RTrim(loc_array[1]));
                                var studentcode = LTrim(RTrim(loc_array[3]));
                                var receiptno = LTrim(RTrim(loc_array[2]));
                                fngetdata($('input[name=radiobutton]:checked').val(), studentcode, receiptno);
                                return false;
                            }
                        });
                    }
                },
                error: function (msg) { }

            });
        }
        //on cheque number enter
        function fngetdata(val,studentcode,receipt) {
            debugger;
            deleteRow('autocompleteTable');

            $.ajax({
                type: "POST",
                data: "{ChequeNo:'" + $('#txtchequeno')[0].value + "',IsUpdate:'" +val+ "',studentcode:'"+studentcode+"',receipt:'"+receipt+"'}",
                url: "ChequeBounce.aspx/GetChequeDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if (msg.d.length > 1) {
                                    if (msg.d[0].isInOutPaid == "-3") {
                                        jAlert('Please enter the Deposit Date before proceeding.', 'Information Message', function (r) {
                                            $('#txtchequeno').val(""); $('#txtchequeno').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        $('#autocompleteTable').show();
                                        $('#table2').hide();
                                        addTableRow('#autocompleteTable', msg);
                                    }
                                } else {
                                    if (msg.d[0].isInOutPaid == "-3") {
                                        jAlert('Please enter the Deposit Date before proceeding.', 'Information Message', function (r) {
                                            $('#txtchequeno').val(""); $('#txtchequeno').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        $('#hiddenstudentcode')[0].value = msg.d[0].StudentCode;
                                        $('#hiddenfeetype')[0].value = msg.d[0].num;
                                        $('#autocompleteTable').hide();
                                        $('#table2').show();
                                        AssignvalueGrid(msg.d[0]);
                                        // fnBindData(msg.d[0].StudentCode)
                                        // $('#table2').show();
                                    }
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtchequeno').focus();
                                    $('#autocompleteTable').show();
                                    $('#table2').hide();
                                });
                                return;
                            }


                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtchequeno').focus();
                                $('#autocompleteTable').show();
                                $('#table2').hide();
                            });
                            return;
                        }


                    }

                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').show();
                    $('#table2').hide();
                    $('#txtchequeno').focus();
                }
            });
        }        
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].BatchCode;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;  
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ChequeNo;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;    
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                             case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='fnBindData(" + msg.d[z].StudentCode + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";

                                break;
                        }
                    }
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
          }
        }
//        function checkLength(el) 
//        {
//          if (el[0].value.length != 6) 
//          {
//            jAlert('Enter 6 digit number.', 'Error Message', function(r) 
//            {
//                    $('#txtchequeno').focus();
//            });
//            return;
//          }                         
//        }
        function fnBindData(studentcode) {
            debugger;
        //on cheque number enter
          //  deleteRow('autocompleteTable');
            $('#hiddenstudentcode')[0].value=studentcode;
            $.ajax({
                type: "POST",  
                data: "{ChequeNo:'" + $('#txtchequeno')[0].value + "',IsUpdate:"+$('input[name=radiobutton]:checked').val()+",studentcode:'"+studentcode+"',standard:'" + $('#ddlclass option:selected').val() + "'}",
                url: "ChequeBounce.aspx/GetChequeDetailswithstudentcode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                
                                $('#autocompleteTable').hide();
                                $('#table2').show();
                                AssignvalueGrid(msg.d[0]);
                              
                            } 
                            else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtchequeno').focus();
                                    $('#autocompleteTable').show();
                                    $('#table2').hide();
                                });
                                return;
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').show();
                    $('#table2').hide();    
                    $('#txtchequeno').focus();
                }
            });
        }
        function AssignvalueGrid(item) {
            debugger;
            $('#txtbatchno')[0].innerHTML=item.BatchCode;
            $('#ddlclass').children('option').remove();
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (item.ClassFor) + "</option>");
            $('#txtapplicant')[0].innerHTML=item.StudentCode; 
            $('#txtname')[0].innerHTML=item.Name; 
            $('#txtgrnumber')[0].innerHTML=item.GRNumber; 
            $('#txtrollnumber')[0].innerHTML=item.RollNumber;  
            //$('#tdstd')[0].innerHTML=item.Class;
            $('#tddivision')[0].innerHTML = item.strClass;  
            $('#tdcontact')[0].innerHTML=item.SelfMobile; 
            $('#tdchequeno')[0].innerHTML=item.ChequeNo; 
            $('#tdchequedate')[0].innerHTML=item.Date; 
            $('#tdbank')[0].innerHTML=item.BankName; 
            $('#tdbranch')[0].innerHTML=item.BranchName;
            $('#tdpaid')[0].innerHTML=item.PaidFee;
            $('#hiddenpaid')[0].value =item.PaidFee;
            $('#txtremarks')[0].value=item.Remarks;
            $('#hiddenuniform')[0].value=item.ID;
            $('#hiddensize')[0].value=item.Source;
            $('#hiddenset')[0].value=item.Year;
            if(item.Isselected){
                $('#chkyes').attr("checked","checked");
                $('#chkno').attr("checked",null);
            }else{
                $('#chkno').attr("checked","checked");
                $('#chkyes').attr("checked",null);
            }    
            
            $('#chkyes').focus();
        }
        function CheckBoxCheck(control) {
            debugger;
            if(control.id=="chkyes"){
                $('#chkyes').attr("checked","checked");
                $('#chkno').attr("checked",null);
            }else{
                $('#chkno').attr("checked","checked");
                $('#chkyes').attr("checked",null);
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
        
        function OnRadioClick(ratio) {  
            deleteRow('autocompleteTable');
            $('#table2 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });

            $('#chkyes').attr('checked', 'checked');
            $('#chkno').prop('checked', null);
           // $('#chkno').hide();
            $('#txtbatchno')[0].innerHTML="";
            $('#txtbatchfor')[0].innerHTML="";
            $('#txtapplicant')[0].innerHTML="";
            $('#txtname')[0].innerHTML="";
            $('#txtgrnumber')[0].innerHTML="";
            $('#txtrollnumber')[0].innerHTML="";
            //$('#tdstd')[0].innerHTML="";
            $('#tddivision')[0].innerHTML="";
            $('#tdcontact')[0].innerHTML="";
            $('#tdchequeno')[0].innerHTML="";
            $('#tdchequedate')[0].innerHTML="";
            $('#tdbank')[0].innerHTML="";
            $('#tdbranch')[0].innerHTML="";
            $('#tdpaid')[0].innerHTML="";
            
            $('#hiddenstudentcode')[0].value="";
            $('#autocompleteTable').show();
            $('#table2').hide();
            var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
                $('#btnsubmit').prop('disabled', null);
                
            $('#txtchequeno')[0].value="";
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#chkno').show();
                $('#txtbankname')[0].value = "";
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtdate')[0].innerHTML = fngetDate();
                $('#txtbankname')[0].value = "";
                
            }
            $('#txtchequeno').focus();
        }
        
        //on insert cheque details
        function InsertUpdateChequeDetails() {
            debugger;
//            deleteRow('autocompleteTable');

            $.ajax({
                type: "POST",
                data: "{StudentCode:'" + $('#hiddenstudentcode')[0].value + "',ChequeNo:'" + $('#txtchequeno')[0].value + "',Remarks:'" + $('#txtremarks')[0].value + "',IsBounce:" + $('input[name=chkyesno]:checked').val() + ",standard:'" + $('#ddlclass option:selected').val() + "',feetype:'" + $('#hiddenfeetype')[0].value + "',uniform:'" + $('#hiddenuniform')[0].value + "',size:'" + $('#hiddensize')[0].value + "',noofset:'" + $('#hiddenset')[0].value + "',paid: '" + $('#hiddenpaid')[0].value + "',date : '" + $('#tdchequedate')[0].innerHTML + "',bank: '" + $('#tdbank')[0].innerHTML + "',branch: '" + $('#tdbranch')[0].innerHTML + "'}",
                url: "ChequeBounce.aspx/InsertUpdateChequeDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            switch (msg.d) {
                                case "50":
                                    jAlert('Cheque  details updated.', 'Information Message', function (r) {
                                        $('#txtchequeno').focus();
                                        $('#table2').hide();
                                        $('#autocompleteTable').show();
                                    });
                                    return;
                                    break;
                                case "100":
                                    jAlert('Cheque  details inserted.', 'Information Message', function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                        $('#txtchequeno').focus();
                                        $('#table2').hide();
                                        $('#autocompleteTable').show();
                                    });
                                  
                                    if ($('input[name=chkyesno]:checked').val() == 1) {
                                        jAlert('Your Cheque Bounced Message has been sent.', 'Information Message', function (r) {
                                            window.location.reload()
                                        });
                                        return;
                                    }
                                    break;
                                default:
                                    jAlert('Error occured.', 'Information Message', function (r) {
                                        $('#txtchequeno').focus();
                                        $('#table2').hide();
                                        $('#autocompleteTable').show();
                                    });
                                    return;
                                    break;
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#table2').hide();
                    $('#txtchequeno').focus();
                    $('#autocompleteTable').show();
                }
            });
        }  
                            
    </script>

    <div class="form">
    <input type="hidden" id="hiddenuniform" enableviewstate="true" />
    <input type="hidden" id="hiddensize" enableviewstate="true" />
    <input type="hidden" id="hiddenset" enableviewstate="true" />
    <input type="hidden" id="hiddenfeetype" enableviewstate="true" />
    <input type="hidden" id="hiddenpaid" enableviewstate="true" />
    <input type="hidden" id="hiddenstudentcode" enableviewstate="true" />
     <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Entries >> Cheque Bounce & Cleared  </span>--%>

        <div class="header" style="color:FloralWhite;padding-left:0px;">
        <center>
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                    class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE
                    </center>
        </div>
        <table id="table1" class="data-table" style="width: 100%;">
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" style="height: 25px;" colspan="3">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:35%;">
                    Cheque No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width:145px;" onblur="DoBlur(this);" class="form-control input-sm" 
                    onkeydown="fnNumericvalidation(this);" maxlength="6"/>
                </td>
              
            </tr>
           
        </table>
        <table cellpadding="1" cellspacing="1" width="100%" id="table2" style="display: none;"  class="data-table">
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Section Code&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtbatchno" style="width: 20%;">
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Student&nbsp;&nbsp;
                </td>
                <td align="left" id="txtapplicant" class="Label" style="width: 20%;">
                </td>
                <td id="txtname" class="Label" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    GR Number&nbsp;&nbsp;
                </td>
                <td id="txtgrnumber" class="Label" style="width: 15%;">
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    Roll No&nbsp;&nbsp;
                </td>
                <td id="txtrollnumber" class="Label">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                <select id="ddlclass" style="width: 130px;" disabled="disabled">
                        <option>Select</option>
                    </select>
                    </td>
                <td class="Label" align="left" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" id="tddivision">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Contact Number&nbsp;&nbsp;
                </td>
                <td class="Label" id="tdcontact" align="left" colspan="3">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="background-color: Navy; color: White;">
                    &nbsp;&nbsp;Cheque Detail
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Cheque No&nbsp;&nbsp;
                </td>
                <td id="tdchequeno" class="Label" align="left" style="width: 15%;">
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" id="tdchequedate">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Bank Name&nbsp;&nbsp;
                </td>
                <td id="tdbank" class="Label" align="left" style="width: 15%;">
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    Branch&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" id="tdbranch">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Cheque Amount&nbsp;&nbsp;
                </td>
                <td class="Label" id="tdpaid" align="left" colspan="3">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Cheque Bounce 
                </td>
                <td colspan="3" align="left" style="width: 15%;">
                    <input type="checkbox" id="chkyes" name="chkyesno" value="1" onclick="CheckBoxCheck(this);" />&nbsp;&nbsp;Yes&nbsp;&nbsp;
                </td>
            </tr>
             <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Cheque Cleared 
                </td>
                <td colspan="3" align="left" style="width: 15%;">
                   <input
                        type="checkbox" id="chkno" name="chkyesno" value="0" onclick="CheckBoxCheck(this);"/>&nbsp;&nbsp;Yes
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Remarks
                </td>
                <td colspan="3" align="left">
                    <textarea rows="0" cols="0" id="txtremarks" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="form-control input-sm" style="width: 50%;"></textarea>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="InsertUpdateChequeDetails();" />
                    <%--<input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />--%>
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="OnRadioClick(rbtnew);" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    No
                </td>
                <%--<td style="width: 5%;">
                    Batch
                </td>--%>
                <td style="width: 5%;">
                    Standard
                </td>
                <td style="width: 25%;">
                    Name
                </td>
                <td style="width: 5%;">
                    Amount
                </td>
                <td style="width: 10%;">
                    Cheque
                </td>
                <td style="width: 5%;">
                    Date
                </td>
                <td style="width: 10%;">
                    Bank Name
                </td>
                <td style="width: 10%;">
                    Branch
                </td>
                <td style="width: 5%;">
                    Contact
                </td>
                <td style="width: 5%;">
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
