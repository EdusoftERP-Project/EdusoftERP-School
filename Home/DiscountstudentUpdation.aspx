<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DiscountstudentUpdation.aspx.cs" Inherits="Entry_DiscountstudentUpdation"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        $(document).ready(function(){
            var array;
            onclickMenu(60);
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
          
           // fngetdataforgrnumber();
            $('#txtbatchno').bind('keyup', function(e) {
                if($('#txtbatchno')[0].value!=""){
                   if($('#txtbatchno')[0].value.length  >=1 ){
                        fngetBatchCodeOnKey($('#txtbatchno'));
                    }    
                }
            });
            
            $('#txtbatchno').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchno')[0].value == "") {
                        jAlert('Please enter value', 'Information Message', function(r) {
                            $('#txtbatchno').focus();
                        });
                        return;
                    }
                    else {
                         $('#ddlclass').get(0).options.length=0
                         $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                         $('#txtdivision')[0].value="";
                          $("#ddlclass").unbind( "change" );
                        if ($('#txtbatchno')[0].value != "" && $('#txtbatchno')[0].value != "YYY"){
                            var loc_array =$('#txtbatchno')[0].value.split('|');
                             $('#txtbatchno')[0].value = loc_array[0];
                            
                            fnGetClass();
                            $('#ddlclass').focus();
                            //fngetdataforgrnumber();
                        }
                         
                    }
                }
            });
            
            $('#txtdivision').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                   if($('#ddlclass option:selected').val()!="0"){
                        if($('#txtdivision')[0].value!="")
                            fngetdataforgrnumber();
                   }     
                }
            });  
            $('#txtbatchno').focus();                      
        });
        
        function OnRadioClick(ratio) {
            $('#hiddenBatchID')[0].value = "";
            $('#table1 input:text,checkbox').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });

           
            deleteRow('autocompleteTable');
           
           
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                //$('#btnsubmit')[0].value = "Update";
            }
            else {
                // $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);

            }
            $('#txtbatchno').focus();
        }        
        //on batchcode enter
        function fngetdataforgrnumber() {

            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data:"{BatchCode:'"+$('#txtbatchno')[0].value+"',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#txtdivision')[0].value+"',Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                url: "DiscountstudentUpdation.aspx/Getdataforgrnumber",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                               $('#hiddenBatchID')[0].value=msg.d[0].ID;
                              
                                addTableRowDetails('#autocompleteTable',msg);
                                $('#txtdivision').focus();
                            }
                        }
                    }    
                },
                error: function(msg) {
                    alert(msg.d);
                }
            });
        }        
        //add /del col in table
        function addTableRowDetails(jQtable, msg) {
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
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass+"/"+ msg.d[z].Division;
                                tds += "</td>";
                                break;
                             case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                              case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;      
                             case 4:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                             case 5:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;    
                             case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += "<input name='grnumer' id='txt_" +msg.d[z].StudentCode+"_"+ msg.d[z].ReceiptNo  + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:35px;'  maxlength='2' value='" + msg.d[z].NO + "' disabled='disabled'/></td>";
                               break;
                             case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                if(msg.d[z].Isselected)
                                    tds += "<input name='Discount' id='" +msg.d[z].StudentCode+"_"+ msg.d[z].ReceiptNo  + "' type='checkbox'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:35px;'  checked='checked' onclick='OnChangecheckbox(this);'/></td>";
                                else
                                    tds += "<input name='Discount' id='" +msg.d[z].StudentCode+"_"+ msg.d[z].ReceiptNo  + "' type='checkbox'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:35px;'  onclick='OnChangecheckbox(this);'/></td>";    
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
            //add keydownenven to textbox
            $('#autocompleteTable input:text').each(function(index) {
                var textbox = $(this)[0];
                fnkeydown(textbox);
            });
        }
       function fnkeydown(control) {
            $(control).bind('keydown', function(e) {
                var key = e.which;

                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        fninsertmarks(splitValue[1],splitValue[2], control.value, control,1);
                    }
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

        

        function fngetBatchCodeOnKey(control) {
            if($(control)[0].value!=""){
                $.ajax({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'"+$(control)[0].value+"'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                        select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0])); 
                                return false;
                            }
                         });
                    },
                    error: function(msg) {
                        jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fnGetClass() {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
                data: "{BatchCode:'" +$('#txtbatchno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#ddlclass').get(0).options.length=0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                       $.each(msg.d, function(index, item) {
                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                       });
                       $('#ddlclass').bind("change",function(){
                            if($(this).val()!="0"){
                                $('#txtdivision').focus();
                                fngetdataforgrnumber();
                             }  
                            
                       });
                    }
                    else {
                        jAlert('Please create class master', 'Information Message', function(r) {
                            $('#ddlclass').focus();
                            
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }
        $.fn.focusNextInputField = function() {
            return this.each(function() {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                }
                return false;
            });
        };
        function fninsertmarks(StudentCode,ReceiptNo, DiscountMonth, control,Ischecked) {
            
            if ($('#txtbatchno')[0].value == "") {
                jAlert('Please enter Section code', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
            }

            var ListDetails = [
                Ischecked,
                DiscountMonth,
                ReceiptNo,
                StudentCode,
                $('#hiddenBatchID')[0].value,
                $('input[name=radiobutton]:checked').val()
                ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "DiscountstudentUpdation.aspx/InsertupdateMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Discount status not updated,please update student master.', 'Information Message', function(r) {
                                            $(control).focus();
                                        });
                                   return;
                                }
                                if (msg.d == "-3") {
                                    jAlert('Roll Number already issued.', 'Information Message', function(r) {
                                        $(control).focus();
                                    });
                                    return;
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            $('#' + control.id).focusNextInputField();
                                            fngetdataforgrnumber();
                                            break;
                                        case "2":
                                            $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();
                                            break;
                                        default:
                                            jAlert('Discount status  not updated.', 'Information Message', function(r) {
                                               $(control).focus();
                                            });
                                            return;
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while updated discount status', 'Error Message', function(r) {
                                   $(control).focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while  updated roll number', 'Error Message', function(r) {
                               $(control).focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                           $(control).focus();
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                       $(control).focus();
                    });
                    return;
                }
            });
        }   
        function OnChangecheckbox(checkbox){
           if(checkbox!=null){
               var  textbox="#txt_"+checkbox.id;
               
               if(checkbox.checked){
                  $(textbox).prop('disabled',null);
                   $(textbox).focus();
               }
               else{
                 $(textbox)[0].value="0";
                  $(textbox).attr('disabled','disabled'); 
                   $(textbox)[0].addClass('inputText');  
                   
                   //if uncheck checkbox
                   var splitValue = checkbox.id.split('_');
                    if (control.value != "") {
                        fninsertmarks(splitValue[0],splitValue[1], "0", textbox,0);
                    }
               }
           }
        }     
    </script>

    <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
        Administrator >>Discount Student Updation</span>
    <div class="header">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;">
            <%--<tr>
               <td align="justify" colspan="3" valign="middle" style="padding-left: 300px;">
                    <input name="trust" type="checkbox" id="rbtrta" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;RTA DISCOUNT&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="trust" id="rbtsvhs" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;TRUST DISCOUNT
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    For Section&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <input id="txtdivision" onfocus="DoFocus(this);" class="inputText" maxlength="1"
                        onkeydown="fnAlphavalidation(this);" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 2%;" align="center">
                    Sr 
                </td>
                <td style="width: 3%;" >
                    Std/Div
                </td>
                <td style="width: 8%;">
                   RN
                </td>
                <td style="width: 5%;">
                   Student Code
                </td>
                <td style="width: 15%;" >
                    Name
                </td>
                <td style="width: 5%;" >
                    GR
                </td>
                <td style="width: 8%;" >
                    Discount Month
                </td>
                <td style="width: 5%;" >
                    Is Discount
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
