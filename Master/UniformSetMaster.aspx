<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="UniformSetMaster.aspx.cs" Inherits="Master_UniformSetMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
    <script type="text/javascript">

       $(document).ready(function() 
        {
             $('#txtuniformtype').focus();
             $('#rbtdelete').hide();
            if($('input[name=radiobutton]:checked').val() == "1" )
            {
             onKeyGet('#txtuniformtype');
            }
             
            var Controlarr=new Array("#btnsubmit","","");
            fnAccessApply(Controlarr);

            $('#txtdate')[0].value=fngetDate();
                       
            $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' }); 
            addTableRow('#UniformTable',0);
            $('#rbtnew').attr('checked', 'checked');
           
            $("#txtdate").blur(function() 
            {
                return validateDate($("#txtdate")[0].value, $("#txtdate"));
            });
             
            if($('input[name=radiobutton]:checked').val() == "1" )
            {
                $('#tdRemaining').hide();
                $('#tdupdatestock').hide();
            }
              
             //li click event
                $('#tabs li a:not(:first)').addClass('inactive');
                $('#tabs li a').click(function() {
                
                    var t = $(this).attr('href');
                    
                   // if ($(this).hasClass('inactive')) { //added to not animate when active
                    //alert(t);
                        $('#tabs li a').addClass('inactive');
                        $(this).removeClass('inactive');
                        $('.tab-section:visible').hide();
                        $(this.hash).show();
                      
                        switch (t) 
                        {                           
                            case "#Uniform":
                                    $('#Uniform').show();
                                    
                                    OnRadioClick($('#rbtnew')[0]);
                                    
                                    $('#rbtnew').attr('checked', 'checked');
                                    $('#rbtexisting').prop('checked', null);
                                   break;       
                          }
                    //}
                    return false;
                });//end click 
        });
         function validateDate(FromDate, FieldName) 
         {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                       // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        } 
        
       function onKeyGet(control)
        {
             $(control).bind('keyup', function(e) 
               {
                    if($(control)[0].value!=""){
                        if($(control)[0].value.length  >=1 )
                        {
                             if($(this)[0].id=="txtuniformtype")
                                fngetUniformType($('#txtuniformtype'));
                            
                        }    
                    }
                });  
         }
//         function onKeyGet(control)
//        {
//            if($('input[name=radiobutton]:checked').val() == "2" )
//            {
//             $(control).bind('keyup', function(e) 
//               {
//                    if($(control)[0].value!=""){
//                        if($(control)[0].value.length  >=1 )
//                        {
//                             if($(this)[0].id=="txtuniformtype")
//                                fngetUniformTypeFee($('#txtuniformtype'));
//                            
//                        }    
//                    }
//                }); 
//              }
//         }
        function OnRadioClick(ratio) 
        {
               $('#btndownload').attr('disabled', 'disabled');
               $('#btnsubmit_order').attr('disabled', null);
               $('#btnsubmit').prop('disabled', null);
               $('#tdRemaining').hide();
               $('#tdupdatestock').hide();
               deleteRow('UniformTable',0);

              if (ratio.value == "2") 
              {
                $('#truniformtype').show();
                $('#txtuniformtype').focus();
                $('#txtuniformtype')[0].value="";
                addTableRow('#UniformTable',0);
                fnGetDetail();
                fngetUniformTypeFee($('#txtuniformtype'));
                $('#tdRemaining').show();
                $('#tdupdatestock').show();
                $('#btnsubmit')[0].value="Update";
                $('#truniformtype').focus();
//                $('#btndelete').hide()
                $('#btnsubmit').show();
             }
        if(ratio.value == "1") 
            {   
                fngetUniformType($('#txtuniformtype'));
                $('#txtuniformtype')[0].value="";
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
//                $('#btndelete').hide()
                $('#btnsubmit').show();
               addTableRow('#UniformTable',0);
            }
        if(ratio.value == "3")
            {
                $('#truniformtype').show();
                $('#txtuniformtype').focus();
                $('#txtuniformtype')[0].value="";
                addTableRow('#UniformTable',0);
//                $('#btndelete').show()
                $('#btnsubmit').hide();
                FunctionDelete();
            } 
        }
        
        function fngetUniformTypeFee()
        {
             $.ajax({
                type: "POST",
                url: "UniformSetMaster.aspx/getUniformTypefee",
                data:"{type:'" + $('#txtuniformtype')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    $('#txtuniformtype').autocomplete({ source: msg.d ,
                                select: function(event, ui) 
                                {
                                    var loc_array = ui.item.value.split('|');
                                    $('#txtuniformtype')[0].value = LTrim(RTrim(loc_array[0])); 
                                    $('#hiddenUniformType')[0].value = LTrim(RTrim(loc_array[2])); 
                                    $('#hiddensize')[0].value=LTrim(RTrim(loc_array[1]));
                                   
                                     if($('#txtuniformtype')[0].value!="")
                                      {
                                        if($('#txtuniformtype')[0].value.length  >=1 )
                                        {
                                           if($('input[name=radiobutton]:checked').val() == "1")
                                            {
                                                 fnGetExistingDetails();
                                            }
                                        }
                                      }
                                    //return false;
                                
                                      if($('#txtuniformtype')[0].value!="")
                                      {
                                        if($('#txtuniformtype')[0].value.length  >=1 )
                                        {
                                           if($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3" )
                                            {
                                            
                                                fnGetDetail();
                                            }
                                        }
                                      }
                                  return false;
                                 }
                               
                            });
                },
                error: function() 
                {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) 
                    {
                    });
                    return;
                }
            });
        }
        
        function fngetUniformType()
        {
             $.ajax({
                type: "POST",
                url: "UniformSetMaster.aspx/getUniformType",
                data:"{type:'" + $('#txtuniformtype')[0].value + "',isupdate:'" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    $('#txtuniformtype').autocomplete({ source: msg.d ,
                                select: function(event, ui) 
                                {
                                    var loc_array = ui.item.value.split('|');
                                    $('#txtuniformtype')[0].value = LTrim(RTrim(loc_array[0])); 
                                    $('#hiddenUniformType')[0].value = LTrim(RTrim(loc_array[2])); 
                                    $('#hiddensize')[0].value=LTrim(RTrim(loc_array[1]));
                                   
                                     if($('#txtuniformtype')[0].value!="")
                                      {
                                        if($('#txtuniformtype')[0].value.length  >=1 )
                                        {
                                           if($('input[name=radiobutton]:checked').val() == "1")
                                            {
                                                 fnGetExistingDetails();
                                            }
                                        }
                                      }
                                    //return false;
                                
                                      if($('#txtuniformtype')[0].value!="")
                                      {
                                        if($('#txtuniformtype')[0].value.length  >=1 )
                                        {
                                           if($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3" )
                                            {
                                            
                                                fnGetDetail();
                                            }
                                        }
                                      }
                                  return false;
                                 }
                               
                            });
                },
                error: function() 
                {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) 
                    {
                    });
                    return;
                }
            });
        }
        
         function addTableRow(jQtable, count) 
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

             count = table.rows.length ;

            jQtable.each(function() 
            {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) 
                {
                    switch (i) 
                    {
                         case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='center'  >";
                            tds+="<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='uniform' id=txtuniform_" + count + " style='width:250px;text-transform:uppercase;'   value='' />";
                            //tds += createTextboxwithvalue(count, "uniform", "250px", '');
                            tds += "</td>";
                            break;
                       case 3:
                            tds += "<td style='width:5%;'align='center'  >";
                            tds += createTextboxwithvalue(count, "size", "230px", '');
                         
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextbox(count, "Amount", "60px", 4);
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextbox(count, "quantity", "60px", 4);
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
            //add keydownenven to textbox
            $('#UniformTable tr:last input:text').each(function(index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
       
        }
        
        function keypress(control) 
        {
            // if (event.keyCode == 13) {
            $(control).bind('keydown', function(e) 
            {
                var key = e.which;
                if (control.id.indexOf('txtNumeric') != -1) 
                {
                    if (key != 13) 
                    {
                        if (
                            (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                            (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                            (key == 37) || (key == 39) || (key == 46)|| (key == 65) || (key == 78)) 
                            {
                            //e.preventDefault();
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                    else if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
                else {
                    if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
            });
        }
        $.fn.focusNextInputField = function() 
        {
            return this.each(function() {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else if (fields.eq(index + 2)[0].disabled == false)
                        fields.eq(index + 2).focus();    
                }
                return false;
            });
        };
        
        function deleteRow(tableID, isCheck) 
        {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
       } catch (e) {
                alert(e);
            }
        }
        
        function fninsertuniform()
         {
            var table = document.getElementById('UniformTable');
            var count = table.rows.length
            
         
            if (count == 1) 
            {
                alert('Please add Uniform details.');
              
                return;
            }
            
            var result;
            var rows = $('#UniformTable tr:gt(0)');
            if ($('input[name=radiobutton]:checked').val() == "2")
                FunctionDelete();
                
            rows.each(function(index) 
            {
                var uniform="",size="",Amount="",quantity="",remaining="",updateStock="";
                var remainingStk="1";
                var StockUpdate1="1";
            
                $(this).children("td").each(function() 
                {
                    if (this.childNodes.length > 0) 
                    {
                        if (this.childNodes[0].type == "text")
                        {
                          
                            if (this.childNodes[0].name == "uniform") 
                            {
                                uniform = this.childNodes[0].value;
                                if (uniform == "") {
                                    jAlert('Please enter uniform type', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "size") 
                            {
                                size = this.childNodes[0].value;
                                if (size == "") {
                                    jAlert('Please enter Uniform size', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "Amount") 
                            {
                                Amount = this.childNodes[0].value;
                                if (Amount == "") {
                                    jAlert('Please enter the rate', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "quantity") 
                            {
                                quantity = this.childNodes[0].value;
                                if (quantity == "") {
                                    jAlert('Please enter Uniform quantity', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "remaining") 
                            {
                                 remaining= this.childNodes[0].value;
                                if (remaining == "") {
                                    jAlert('Please enter Uniform quantity', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                                remainingStk="2";
                            }
                            else if (this.childNodes[0].name == "StockUpdate") 
                            {
                                 updateStock= this.childNodes[0].value;
                                if (updateStock == "") {
                                    jAlert('Please enter Uniform quantity', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                                StockUpdate1="2";
                            }
                  
                      if($('input[name=radiobutton]:checked').val()=="1")
                      {
                          if ( size != "" && Amount != "" && quantity !="" ) 
                          {
                                var ListDetails = [
                                                uniform,size,Amount,quantity,
                                                $('input[name=radiobutton]:checked').val(),
                                                $('#hiddenUniformType')[0].value,$('#txtdate')[0].value
                                  ];
                                  $('#btnsubmit').prop('disabled', 'disabled');
                                var jsonText = JSON.stringify({ ilist: ListDetails });

                                        $.ajax({
                                            type: "POST",
                                            data: jsonText,
                                            url: "UniformSetMaster.aspx/InsertupdateuniformDetails",
                                            contentType: "application/json; charset=utf-8",
                                            dataType: "json",
                                            async: false,
                                            success: function(msg) 
                                            {
                                                result = msg.d;
                                            },
                                            error: function(msg) 
                                            {
                                                jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                                                    
                                                });
                                                return;
                                           }
                                        });
                                }
                            
                            }
                            else
                            {
                                if ( size != "" && Amount != "" && quantity !="" && remainingStk=="2" && StockUpdate1=="2") 
                                {
                                    var ListDetails = [
                                                    uniform,size,Amount,quantity,
                                                    $('input[name=radiobutton]:checked').val(),
                                                    $('#hiddenUniformType')[0].value,
                                                    updateStock
                                      ];
                                      $('#btnsubmit').prop('disabled','disabled');
                                    var jsonText = JSON.stringify({ ilist: ListDetails });

                                            $.ajax({
                                                type: "POST",
                                                data: jsonText,
                                                url: "UniformSetMaster.aspx/InsertupdateuniformDetails",
                                                contentType: "application/json; charset=utf-8",
                                                dataType: "json",
                                                async: false,
                                                success: function(msg) 
                                                {
                                                    result = msg.d;
                                                },
                                                error: function(msg) 
                                                {
                                                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                                                        
                                                    });
                                                    return;
                                               }
                                            });
                                    } 
                            }
                            
                        }
                    }
                    
                });
            });
            //message
            if (result != "") 
            {
                if (result != "Error") 
                {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Uniform details already exists.', 'Information Message', function(r) {
                                
                            });
                            return;
                            }
                        if (result == "100") {
                            jAlert('Uniform details inserted.', 'Information Message', function(r) {
                                
                            });
                            return;
                            }
                        if (result == "50") {
                            jAlert('Uniform details not inserted.', 'Information Message', function(r) {
                                
                            });
                        }
                        if (result == "10") {
                            jAlert('Uniform details already existed.', 'Information Message', function(r) {
                                
                            });
                            return;
                        }
                        else {
                            switch (result) 
                            {
                               
                                case "100":
                                    jAlert('Uniform details inserted.', 'Information Message', function(r) {
                                       
                                    });
                                    break;
                                case "2":
                                    jAlert('Uniform details updated.', 'Information Message', function(r) {
                                        
                                    });
                                    break;
                                case "50":
                                    jAlert('Uniform details not inserted.', 'Information Message', function(r) {
                                        
                                    });
                                    break;
                                default:
                                    jAlert('Uniform details not updated.', 'Information Message', function(r) {
                                       
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                            
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Uniform details', 'Error Message', function(r) {
                       
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                   
                });
                return;
            }
        }
        
        function FunctionDelete() 
        {
            $.ajax({
                type: "POST",
                url: "UniformSetMaster.aspx/FunctionDelete",
                data: "{uniformtype:'"+ $('#txtuniformtype')[0].value +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function(msg) {

                },
                error: function() 
                {
                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchcode').focus();
                     });
                }
            });
        }
        
        function fnGetExistingDetails()
         {
            if($('#txtuniformtype')[0].value==""){
                jAlert('Please Enter Uniform Type.', 'Information Message', function(r) {
                $('#txtuniformtype').focus();
                });
                return;
                }
            $.ajax({
                type: "POST",
                url: "UniformSetMaster.aspx/GetExistingDetails",
                data: "{uniformtype:'"+$('#txtuniformtype')[0].value+"',size:'"+$('#hiddensize')[0].value+"',ID:'"+$('#hiddenUniformType')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {                        
                        addTableRowwithvalue('#UniformTable', msg);
                    } 
                    else 
                    {
                        deleteRow('UniformTable', 0);
                        jAlert('Record not found or Already existed', 'Information Message', function(r) { });

                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
                }
            });
    
        }
       function addTableRowwithvalue(jQtable, msg) 
        {
            deleteRow('UniformTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) 
            {
                var count = table.rows.length ;

                jQtable.each(function() {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) 
                    {
                        switch (i) 
                        {
                       
                       case 0:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += createcheckBox(count, "_" + count);
                             tds += "</td>";
                             break;
                       case 1:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                       case 2:
                            tds += "<td style='width:10%;'align='center' >";
                            tds+="<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='uniform' id=txtuniform_" + count + " style='width:250px;text-transform:uppercase;'   value='"+msg.d[z].uniform+"' readonly/>";

                           // tds += createTextboxwithvalue(count, "uniform", "250px", msg.d[z].uniform);
                            tds += "</td>";
                            break;
                       case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds+="<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='size' id=txtsize_" + count + " style='width:250px;text-transform:uppercase;'   value='"+msg.d[z].size+"' readonly/>";
                           // tds += createTextboxwithvalue(count, "size", "250px", msg.d[z].size);
                         
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            var Amount=(msg.d[z].Rate==null?0.00:msg.d[z].Rate);
                            tds += createNumericTextboxwithvalue(count, "Amount", "40px", 6,Amount);
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            if($('input[name=radiobutton]:checked').val() == "2")
                            {
                                  tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='quantity' id='txtNumericquantity_" + count + "' style='width:40px' maxlength='6'  value='" + msg.d[z].NewAmount + "' readonly/>";
                            }
                            else
                            tds += createNumericTextboxwithvalue(count, "quantity", "40px", 6,msg.d[z].NewAmount);
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td readonly='readonly' style='width:5%;'align='center' >";
                                if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3")
                                {
                                           tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='remaining' id='txtNumericremaining_" + count + "' style='width:40px' maxlength='6'  value='" + msg.d[z].NO + "' readonly/>";

                                   //tds += createNumericTextboxwithvalue(count, "remaining", "40px", 6,msg.d[z].NO);
                                 }
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td readonly='readonly' style='width:5%;'align='center' >";
                                if ($('input[name=radiobutton]:checked').val() == "2" || $('input[name=radiobutton]:checked').val() == "3")
                                    tds += createNumericTextboxwithvalue(count, "StockUpdate", "40px", 6,'');
                            tds += "</td>";
                            break;
                    }
                }

                    tds += '</tr>';

                    if ($('tbody', this).length > 0) 
                    {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }

                });
             }
          //add keydownenven to textbox
            $('#UniformTable input:text').each(function(index)
            {
                var textbox = $(this)[0];
                keypress(textbox);
            });
       
        }
        
       function fnGetDetail()
         {
            if($('#txtuniformtype')[0].value==""){
                jAlert('Please Enter Uniform Type.', 'Information Message', function(r) {
                $('#txtuniformtype').focus();
                });
                return;
                }
            $.ajax({
                type: "POST",
                url: "UniformSetMaster.aspx/GetDetails",
                data: "{uniformtype:'"+$('#hiddenUniformType')[0].value+"',size:'"+$('#hiddensize')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {                        
                        addTableRowwithvalue('#UniformTable', msg);
                    } 
                    else 
                    {
                        deleteRow('UniformTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });

                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
                }
            });
    
        }
        
        
         
        
    </script>

    <input type="hidden" id="hiddenUniformType" enableviewstate="true" />
    <input type="hidden" id="hiddensize" enableviewstate="true" />
    <div class="form" id="dvform">
    <div class="header" style="padding-left:38%;background-color:#060613">
    <a href="BookStockMaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"  
            name="menu" onclick="window.open('BookStockMaster.aspx','_self');" />&nbsp;&nbsp;BOOK STOCK&nbsp;&nbsp;</a>
        <a href="UniformSetMaster.aspx"><input type="radio" value="3" checked="checked" id="rbtcomputer" class="inputRadio"
           name="menu" onclick="window.open('UniformSetMaster.aspx','_self');" />&nbsp;&nbsp;UNIFORM STOCK</a>
           </div>
        <ul id="tabs">
            <li><a href="#Uniform">Uniform Stock</a></li>
        </ul>
        <div id="Uniform" class="tab-section">
            <div class="header" style="background-color:#D6E5F5;color:#050D14;">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                <input type="radio" value="3" id="rbtdelete" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;DELETION--%>
            </div>
            <table class="data-table" width="100%" id="table1">
                <tr id="trdate">
                    <td class="Label" align="right" style="width: 40%;">
                        Date
                    </td>
                    <td>
                        <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr id="truniformtype">
                    <td class="Label" align="right" style="width: 40%;">
                        Uniform Type
                    </td>
                    <td>
                        <input id="txtuniformtype" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            style="width: 60%;" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="plus" type="button" value="+&nbsp;" onclick=" addTableRow('#UniformTable',0);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add Uniform details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('UniformTable',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter Uniform details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table class="data-table" id="UniformTable">
                <tr align="center">
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Uniform Type
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Size
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Quantity
                    </td>
                    <td id="tdRemaining" class="Label" style="width: 10%;" align="center">
                        Remaining
                    </td>
                    <td id="tdupdatestock" class="Label" style="width: 10%;" align="center">
                        Update Stock
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertuniform();" />
                        <%--<input class="button" id="btndelete" value="Delete" type="button" onclick="FunctionDelete();" />--%>
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    </td>
                </tr>
            </table>
        </div>

</asp:Content>
