<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffFoodingEntry.aspx.cs" Inherits="HR_StaffFoodingEntry" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $('#txtstartdate').bind('keyup', function (e) {
                debugger;
                if ($('#txtstartdate')[0].value != "") {
                    if ($('#txtstartdate')[0].value.length >= 1) {
                        getuserdetails($('#txtstartdate'));
                    }
                }
            });
        });



        function getuserdetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffFoodingEntry.aspx/GetUsersName",
                data: "{UserId:'" + $('#txtstartdate')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtstartdate').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            debugger;
                            var loc_array = ui.item.value.split('|');
                            //                            $('#hiddenstaffID')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtstartdate')[0].value = LTrim(RTrim(loc_array[1]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Describtion' + msg.d, 'Information Message')
                }
            });
        }
        var amount = 0;
        function fnInsertExpencesDetails() {
            deleteRow('autocompleteTable');
            debugger;
            $.ajax({
                type: "post",
                url: "StaffFoodingEntry.aspx/getformfee",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable');
                        addTableRow('#autocompleteTable', msg);
                        $('#btnDisplay').prop('disabled', false);
                       
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#txtUsername').focus;
                        });
                        return;
                    }
                },
                error: function () {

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

        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
    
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
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:20%;'align='center'>";
                                    tds += (msg.d[z].Total1);
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:20%;'align='left'>";
                                    tds += (msg.d[z].FormNumber);
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox1' name='checkbox'" + count + " id='chk_'" + count + "' value='' onclick='bookentry()' /> ";

                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox1' name='checkbox'" + count + " id='chk1_'" + count + "' value='' onclick='bookentry()' /> ";

                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox1' name='checkbox'" + count + " id='chk2_'" + count + "' value='' onclick='bookentry()' /> ";

                                    tds += "</td>";
                                    break;

                                case 6:
                                    tds += "<td style='width:20%;' align='left' >";
                                    //							
                                    tds += "<input name='tdbalance1'  id='tdbalance_" + msg.d[z].Total1 + "_" + msg.d[z].FormNumber + "'  type='text' class='form-control input-sm'  style='width:100px;background-color:yellow;'   value='" + amount + "' disabled='disabled'/></td>";


                                    //tds += "<td style='width:20%;' align='left' name='tdbalance1' id='tdbalance_" + msg.d[z].Total1 + "_" + msg.d[z].FormNumber + "' ></td>";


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
            //            jQtable.each(function () {
            //               
            //               
            //            });

        }
        function bookentry() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffFoodingEntry.aspx/GetBookFees",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != 'null' || msg.d != '') {
                        getfees(msg);


                    }

                },
                error: function () {
                }
            });

            }
       

        function getfees(item)
        {
            debugger;
           
            if (chk_.checked) {
                $('#hiddenbreakfast')[0].value = item.d[0].Access;
            
            }
            else {
                $('#hiddenbreakfast')[0].value = "0";
            }
            if (chk1_.checked) {
                $('#hiddenlunch')[0].value = item.d[0].AccountType;
            }
            else {
                $('#hiddenlunch')[0].value = "0";
            }

            if (chk2_.checked) {
                $('#hiddendinner')[0].value = item.d[0].Acadmicyear;
            }
            else {
                $('#hiddendinner')[0].value = "0";
            }

            //amount = parseFloat(($('#hiddenbreakfast')[0].value) + ($('#hiddenlunch')[0].value) + ($('#hiddendinner')[0].value));
      amount= (parseFloat($('#hiddenbreakfast')[0].value) + parseFloat($('#hiddenlunch')[0].value) + parseFloat($('#hiddendinner')[0].value));

         
//           $('#tdbalance')[0].innerHTML = "";
      $('#hiddentotal')[0].value = amount;

     // document.getElementsByName('.tdbalance1_').value = amount;
        }




        //insert


        function fninsertrollno() {
            debugger;
            var table = document.getElementById('autocompleteTable');

            var count = table.rows.length;
            var name = "", id = "", brk = "", lun = "", dinner = "", total = "";
            var result;
            var rows = $('#autocompleteTable tr:gt(0)');
            rows.each(function (index) {
                var total = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        debugger;

                        if (this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "tdbalance1") {

                                total = this.childNodes[0].value;
                                var splitValue = this.childNodes[0].id.split('_');
                                if ($('#chk_').is(':checked')) {
                                    brk = 1;
                                }
                                if ($('#chk1_').is(':checked')) {
                                    lun = 1;
                                }
                                if ($('#chk2_').is(':checked')) {
                                    dinner = 1;
                                }
                              

                            }
                            debugger;
                            var ListDetails = [
                        total,
                         splitValue[1],
								               splitValue[2],
								brk,
							lun,
								dinner,


										];

                            $('#btnSave').prop('disabled', 'disabled');
                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "StaffFoodingEntry.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;

						    },
						    error: function (msg) {

						    }
						});

                        }

                    }

                });


            });

        }  


</script>
  <input type="hidden" id="hiddenbreakfast" enableviewstate="true" />
    <input type="hidden" id="hiddentotal" enableviewstate="true" />
  <input type="hidden" id="hiddenlunch" enableviewstate="true" />
  <input type="hidden" id="hiddendinner" enableviewstate="true" />
   <input type="hidden" id="hiddenamount" enableviewstate="true" />
 <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR>> Staff Food Entry</span>--%>
        <div class="header" style="padding-left: 40%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="StaffFooding.aspx">
                        <input type="radio"  value="9"   id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('StaffFooding.aspx','_self');" />&nbsp;&nbsp;STAFF FOODING 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="StaffFoodingEntry.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"  checked="checked"
                            name="menu" onclick="window.open('StaffFoodingEntry.aspx','_self');" />&nbsp;&nbsp;STAFF FOODING ENTRY
                        </a>
                </td>
                <td id="g45">
                <a href="foodentryreports.aspx">
                <input type="radio" value="3" id="rbreport" class="inputRadio"  
                  name="menu" onclick="window.open('foodentryreports.aspx','_self');"/>STAFF FOODING REPORT
                </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table width="50%" id="tbladdition" class="table table-striped table-condensed" border='0'>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    STAFF NAME&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 130px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
               <%-- <td class="Label" align="right">
                    End Date&nbsp;&nbsp;
                </td>
                 <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 110px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>--%>
                
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="button btn-primary" id="btnSubmit" type="button" value="Submit" onclick="fnInsertExpencesDetails()" />&nbsp;
                     <input class="button btn-primary" id="Button2" type="button" value="Calcuate" onclick="fnInsertExpencesDetails()" />
                      <input class="button" id="Button3" type="button" style="background-color:lightgrey" value="Save" onclick="fninsertrollno()" />
                 <%--   <input class="button" id="btnDisplay" type="button"style="background-color:orange" value="Print" onclick="fngetGenerated()"
                        disabled="disabled" />&nbsp;--%>
                    <input class="button btn-danger" style="background-color:red" id="btnClear" type="button" value="Clear" onclick="location.href='../HR/StaffFoodingEntry.aspx'" />&nbsp;
                  <%--  <input class="button" id="Button1" type="button" style="background-color:lightgrey" value="Save" onclick="fninsertrollno()" />--%>
                    <input class="button" id="btnclear" type="button" style="background-color:lightgrey" value="Exit" onclick="location.href='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td>
                    Sr No
                </td>
                <td>
                   Name
                </td>
               
                <td>
                  ID
                </td>
                <td>
                  BreakFast
                </td>
                <td>
                   Lunch
                </td>
                 <td>
                   Dinner
                </td>
                <td>
                 Total Amount
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

