<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookSetMaster.aspx.cs" Inherits="Master_BookSetMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">

        $(document).ready(function() 
        {
           
            
            onKeyGetClass('#txtbatchno');
            onKeyGetClass('#txtbatchno_notebook');
            onKeyGetClass('#txtbatchno_order');
            
           //change disabeled if full rigths user not login.
           //change disabeled if full rigths user not login.
           var Controlarr=new Array("#btnsubmit","","");
           fnAccessApply(Controlarr);
                       
            $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtbatchno').focus();
            addTableRow('#WorkBookTable',0);
            $('#rbtnew').attr('checked', 'checked');
            $("#txtdate").blur(function() {
                return validateDate($("#txtdate")[0].value, $("#txtdate"));
            });
             $('#txtdate')[0].value=fngetDate();
              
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
                            case "#Workbook":
                                $('#Workbook').show();
                                $('#txtbatchno').focus();
                                
                                OnRadioClick($('#rbtnew')[0]);
                                
                                $('#rbtnew').attr('checked', 'checked');
                                $('#rbtexisting').prop('checked', null);
                               break;
                             case "#Notebook":
                                $('#Notebook').show();
                                $('#txtbatchno_notebook').focus();
                                
                                OnRadioClick($('#rbtnew_notebook')[0]);
                                
                                $('#rbtnew_notebook').attr('checked', 'checked');
                                $('#rbtexisting_notebook').prop('checked', null);
                               
                                break;
                             case "#Order_books":
                                $('#Order_books').show();
                                
                                $('#rbtnew_order').attr('checked', 'checked');
                                $('#rbtexisting_order').prop('checked', null);
                               
//                                OnRadioClick( $('#rbtnew_order')[0]);
                                    OnRadioClick(1);
                                $('#txtbatchno_order').focus()
                          }
                    //}
                    return false;
                });//end click 
                
                 $('#txtbatchno').bind('keyup', function(e) {
                if ($('#txtbatchno')[0].value.length > 1) {
                    if ($('#txtbatchno')[0].value != "") {
                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
                    }
                }
            });
           
           $('#ddlclass').bind('change',function (){
             if ($('input[name=radiobutton]:checked').val() == "2") 
                                        {
                                            fnGetExistingDetails();  }
                                       
            });
               
        });
        
        
        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
//                        if ($('input[name=radiobutton]:checked').val() == "1"||$('input[name=radiobutton]:checked').val() == "2") 
//                        {
                            $('#txtbatchno_order').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno_order')[0].value = LTrim(RTrim(loc_array[1]));
//                                $('#txtbatchcode')[0].value = LTrim(RTrim(loc_array[1]));
                                fngetStandard($('#txtbatchno_order')[0].value);
                                  
                                return false;
                            }
                        });
//                        }
                        else {
                            $('#txtbatchcode').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchcode')[0].value = LTrim(RTrim(loc_array[1]));
                                fnGetExistingotherDetails($('#txtbatchcode')[0].value);
                                GetAdditionalType(0);
                                return false;
                            }
                        });
                        }
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
     
         function validateDate(FromDate, FieldName) {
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
        
        
        
        function onKeyGetClass(control)
        {

              $(control).bind('keydown', function(e)
               {
                    var key = e.which;
                    if (key == 13) 
                    {
                        e.preventDefault();
                        if($(this)[0].id=="txtbatchno")
                             fngetStandard($('#ddlclass'),$('#txtbatchno') );                       
                        else if($(this)[0].id=="txtbatchno_notebook")
                            fngetStandard($('#ddlclass_notebook'),$('#txtbatchno_notebook'));
                        else if($(this)[0].id=="txtbatchno_order")
                            fngetStandard($('#ddlclass_order'),$('#txtbatchno_order'));
                    }
              });
               $(control).bind('keyup', function(e) 
               {
                    if($(control)[0].value!=""){
                        if($(control)[0].value.length  >=1 )
                        {
//                             if($(this)[0].id=="txtbatchno")
//                                fngetBatchCodeOnKeyPress($('#txtbatchno'));
                             if($(this)[0].id=="txtbatchno_notebook")
                                fngetBatchCodeOnKeyPress($('#txtbatchno_notebook'));
                             else if($(this)[0].id=="txtbatchno_order")
                                fngetBatchCodeOnKeyPress($('#txtbatchno_order'));

                        }    
                    }
                });
              }
        
        function OnRadioClick(ratio) 
        {
               $('#btndownload').attr('disabled', 'disabled');
                $('#btnsubmit_order').attr('disabled', null);
               
                $('#ddlclass').unbind( "change" );
                deleteRow('NoteBookTable', 0);
             
                deleteRow('WorkBookTable',0);
              
                deleteRow('OrderTable',0);
                
              if (ratio.value == "2") 
              {
               
                $('#btnsubmit')[0].value = "Update";
                
                $('#ddlclass').val("0")
                $('#txtbatchno')[0].value="";
                
                addTableRow('#WorkBookTable',0);
                $('#txtbatchno').focus();
              }
            else if(ratio.value == "1") 
            { 
//                $('#rbtnew').attr('checked', 'checked');
//                $('#rbtexisting').prop('checked', null);
            
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                
               addTableRow('#WorkBookTable',0);
               
                $('#ddlclass').val("0");
                $('#txtbatchno')[0].value="";
                $('#txtbatchno').focus();
            }
            
          if (ratio.value == "4")
          {
               
                addTableRowNotebook('#NoteBookTable',0);
                
                $('#btnSubmit_NoteBook')[0].value = "Update";
                
                $('#ddlclass_notebook').val("0");
                $('#txtbatchno_notebook')[0].value="";
                $('#txtbatchno_notebook').focus();
             }
          else if(ratio.value == "3") 
          {
               
                addTableRowNotebook('#NoteBookTable',0);
                
                $('#btnSubmit_NoteBook')[0].value = "Submit";

                $('#ddlclass_notebook').val("0");
                $('#txtbatchno_notebook')[0].value="";
                $('#txtbatchno_notebook').focus();
           }

          else if(ratio == "1") 
          { 
             $('#ddlclass_order').val("0");
             $('#txtbatchno_order')[0].value="";
           }
        }    
        
     //workbook module
     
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
                            tds += "<td style='width:10%;'align='center' >";
                            tds += createTextboxwithvalue(count, "subject", "250px", '');
                            tds += "</td>";
                            break;
                       case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createTextboxwithvalue(count, "Workbook_name", "250px", '');
                         
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createTextboxwithvalue(count, "publication", "250px", '');
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createNumericTextbox(count, "rate", "40px", 4);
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
            $('#WorkBookTable tr:last input:text').each(function(index) {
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

                //replace text
//                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }
        
        function fninsertWorkbook()
         {
            var table = document.getElementById('WorkBookTable');

            var count = table.rows.length
            if($('#txtbatchno')[0].value==""){
                    jAlert('Please enter the Section code', 'Error Message', function(r) {
                       $('#txtbatchno').focus();  
                   });
                    return;
             }
            else if($('#ddlclass option:selected').text()=="0"){
                    jAlert('Please Select the class ', 'Error Message', function(r) {
                         $('#ddlclass').focus(); 
                   });
                    return;
            }
            if (count == 1) {
                alert('Please add course details.');
                //$('#txtbatchno').focus();
                return;
            }
            var result;
            var rows = $('#WorkBookTable tr:gt(0)');
            if ($('input[name=radiobutton]:checked').val() == "2")
                FunctionDelete();
                
            rows.each(function(index)
             {
                var subject="",name="",publication="",rate=0;
                $(this).children("td").each(function() {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                          
                            if (this.childNodes[0].name == "subject") {
                                subject = this.childNodes[0].value;
                                if (subject == "") {
                                    jAlert('Please enter subject name', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "Workbook_name") {
                                name = this.childNodes[0].value;
                                if (name == "") {
                                    jAlert('Please enter workbook name', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "publication") {
                                publication = this.childNodes[0].value;
                                if (publication == "") {
                                    jAlert('Please enter publication name', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "rate") {
                                rate = this.childNodes[0].value;
                                if (rate == "") {
                                    jAlert('Please enter the rate', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            
             
                  if (name != "" && publication != "" && rate != "" ) 
                  {
                    var ListDetails = [
                                    $('#ddlclass option:selected').text(),
                                    subject,name,publication,rate,
                                    $('input[name=radiobutton]:checked').val()
                      ];
                    var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "booksetmaster.aspx/InsertupdateWorkBookDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function(msg) {
                                        result = msg.d;
                                    },
                                    error: function(msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                                            //ClearForm();
                                        });
                                        return;
                                   }
                                });
                            }
                        }
                    }
                });
            });
            //message
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Workbook details already exists.', 'Information Message', function(r) {
//                                $('#btnsubmit').prop('disabled', null);
//                                $('#txtcode').focus();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Workbook details inserted.', 'Information Message', function(r) {
                                        // $('#txtbatchno')[0].value = msg.d;
                                    });
                                    break;
                                case "2":
                                    jAlert('Workbook details updated.', 'Information Message', function(r) {
                                        // $('#txtcode').focus();
                                    });
                                    break;
                                default:
                                    jAlert('Workbook details not updated.', 'Information Message', function(r) {
                                        // $('#txtcode').focus();
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                            //$('#txtbatchno').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Workbook details', 'Error Message', function(r) {
                        //$('#txtbatchno').focus();
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                    //ClearForm();
                });
                return;
            }
        }
        
        function FunctionDelete() 
        {
            $.ajax({
                type: "POST",
                url: "booksetMaster.aspx/FunctionDelete",
                data: "{strclass:'"+$('#ddlclass option:selected').text()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function(msg) {

                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
                     });
                }
            });
        }
        
        function fnGetExistingDetails()
         {
          if ($('input[name=radiobutton]:checked').val() == "2") 
                                        {
                                            
            if($('#txtbatchno')[0].value==""){
                jAlert('Please select Section.', 'Error Message', function(r) {
                $('#txtbatch').focus();
                });
                return;
                }
            else if($('#ddlclass option:selected').text()=="0"){
                jAlert('Please select class.', 'Error Message', function(r) {
                $('#ddlclass').focus();
                });
                return;
             }
            $.ajax({
                type: "POST",
                url: "BookSetMaster.aspx/GetExistingDetails",
                data: "{strclass:'"+$('#ddlclass option:selected').text()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {                        
                        addTableRowwithvalue('#WorkBookTable', msg);
                    } else {
                        deleteRow('WorkBookTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });

                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
                }
            });
    }
        }
        
        function addTableRowwithvalue(jQtable, msg) 
        {
            deleteRow('WorkBookTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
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
                    for (var i = 0; i < n; i++) {
                        switch (i) {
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
                            tds += createTextboxwithvalue(count, "subject", "250px", msg.d[z].Subject);
                            tds += "</td>";
                            break;
                       case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createTextboxwithvalue(count, "Workbook_name", "250px", msg.d[z].Workbook_name);
                         
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createTextboxwithvalue(count, "publication", "250px", msg.d[z].Publication);
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createNumericTextboxwithvalue(count, "rate", "40px", 6,msg.d[z].Rate);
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
          //add keydownenven to textbox
            $('#WorkBookTable input:text').each(function(index) 
            {
                var textbox = $(this)[0];
                keypress(textbox);
            });
       
        }
 // notebook module  
        function fninsertNoteBook() 
        {
            var table = document.getElementById('NoteBookTable');
            var count = table.rows.length
            
            if($('#txtbatchno_notebook')[0].value==""){
                    jAlert('Please enter the Section code', 'Error Message', function(r) {
                       $('#txtbatchno_notebook').focus();  
                   });
                   return;
            }
            else if($('#ddlclass_notebook option:selected').val()=="0"){
                    jAlert('Please Select the class ', 'Error Message', function(r) {
                         $('#ddlclass_notebook').focus(); 
                   });
                    
                    return;
            }
            if (count == 1) {
                    alert('Please add course details.');
                    //$('#txtbatchno').focus();
             }
                    var result;
                    var rows = $('#NoteBookTable tr:gt(0)');
                        if ($('input[name=radiobutton1]:checked').val() == "4")
                            FunctionDeleteNoteBook();
                            
                        rows.each(function(index) {
                            var notebook="",pages="",quantity="",rate=0,subject="";
                            $(this).children("td").each(function() {
                                if (this.childNodes.length > 0) {
                                    if (this.childNodes[0].type == "text") {
                          //  alert(this.childNodes[0].value);
                            if (this.childNodes[0].name == "notebook") {
                                notebook = this.childNodes[0].value;
                                if (notebook == "") {
                                    jAlert('Please enter notebook name', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "subject") {
                                subject = this.childNodes[0].value;
                                if (subject == "") {
                                    jAlert('Please enter the subject', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                           else if (this.childNodes[0].name == "pages") {
                                pages = this.childNodes[0].value;
                                if (pages == "") {
                                    jAlert('Please enter the pages', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "quantity") {
                                quantity = this.childNodes[0].value;
                                if (quantity == "") {
                                    jAlert('Please enter the quantity', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "rate") {
                                rate = this.childNodes[0].value;
                                if (rate == "") {
                                    jAlert('Please enter the rate', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            
            
                  if (notebook != "" && pages != "" && quantity != "" && rate != "" && subject!="") {
                    var ListDetails = [
                                    $('#ddlclass_notebook option:selected').text(),
                                    notebook,pages,quantity,rate,subject];
                      
                    var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "booksetmaster.aspx/InsertupdateNoteBookDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function(msg) {
                                        result = msg.d;
                                    },
                                    error: function(msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                                            //ClearForm();
                                        });
                                        return;
                                   }
                                });
                            }
                        }
                    }
                });
            });
            //message
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Notebook details already exists.', 'Information Message', function(r) {
//                                $('#btnsubmit').prop('disabled', null);
//                                $('#txtcode').focus();
                             });
                        }
                        else {
                            switch ($('input[name=radiobutton1]:checked').val()) {
                                case "3":
                                    jAlert('Notebook details inserted.', 'Information Message', function(r) {
                                        
                                    });
                                    break;
                                case "4":
                                    jAlert('Notebook details updated.', 'Information Message', function(r) {
                                      
                                    });
                                    break;
                                default:
                                    jAlert('Notebook details not updated.', 'Information Message', function(r) {
                                  
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                            //$('#txtbatchno').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                        //$('#txtbatchno').focus();
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                    //ClearForm();
                });
                return;
            }
        }
        
        function FunctionDeleteNoteBook() {
            $.ajax({
                type: "POST",
                url: "booksetMaster.aspx/FunctionDeleteNoteBook",
                data: "{strclass:'"+$('#ddlclass_notebook option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function(msg) {

                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
                     });
                }
            });
        }
        
        function fnGetExistingDetailsNoteBook()
        {
           if($('#txtbatchno_notebook')[0].value==""){
                jAlert('Please select Section.', 'Error Message', function(r) {
                $('#txtbatch_notebook').focus();
                });
                return;
                }
            else if($('#ddlclass_notebook option:selected').val()=="0"){
                jAlert('Please select class.', 'Error Message', function(r) {
                $('#ddlclass_notebook').focus();
                });
                return;
           }
            $.ajax({
                type: "POST",
                url: "BookSetMaster.aspx/GetExistingDetailsNoteBook",
                data: "{strclass:'"+$('#ddlclass_notebook option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {                        
                        addTableRowwithvalueNoteBook('#NoteBookTable', msg);
                    } else {
                        deleteRow('NoteBookTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });

                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { deleteRow('CodeTable', 0);  });
                }
            });
        }
        
        function addTableRowNotebook(jQtable, count) 
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

             count = table.rows.length ;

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
                            tds += createTextboxwithvalue(count, "subject", "300px",'');
                            tds += "</td>";
                            break
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                         tds += createTextboxwithvalue(count, "notebook", "300px", '');
                            tds += "</td>";
                            break;
                            
                       case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextbox(count, "pages", "50px", 3);
                         
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextbox(count, "quantity", "50px", 4);
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createNumericTextbox(count, "rate", "50px", 4);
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
            $('#NoteBookTable tr:last input:text').each(function(index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        
        function addTableRowwithvalueNoteBook(jQtable, msg) 
        {
            deleteRow('NoteBookTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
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
                    for (var i = 0; i < n; i++) {
                        switch (i) {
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
                            tds += createTextboxwithvalue(count, "subject", "300px",msg.d[z].Subject );
                            tds += "</td>";
                            break
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                         tds += createTextboxwithvalue(count, "notebook", "300px",msg.d[z].Notebook_name );
                            tds += "</td>";
                            break;
                            
                       case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "pages", "50px", 3,msg.d[z].page );
                         
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "quantity", "50px", 4,msg.d[z].Quantity );
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createNumericTextboxwithvalue(count, "rate", "50px", 4,msg.d[z].Rate);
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
         //add keydownenven to textbox
            $('#NoteBookTable input:text').each(function(index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        
   //purchase order books module
   
        function fnGetOrderDetails(isUpdated)
        {
           if ($('#txtbatchno_order')[0].value==""){
                    jAlert('Please select Section.', 'Error Message', function(r) 
                    {
                    $('#txtbatchno_order').focus();
                    });
                return;
                }
            else if($('#ddlclass_order option:selected').val()=="0")
            {
                    jAlert('Please select class.', 'Error Message', function(r) 
                    {
                    $('#ddlclass_order').focus();
                    });
                return;
           }
          if (isUpdated==1)
          {
              if ($('#txtdate')[0].value==""){
                        jAlert('Please select Section.', 'Error Message', function(r) {
                        $('#txtdate').focus();
                        });
                    return;
              }
          }
         $.ajax({
                type: "POST",
                url: "BookSetMaster.aspx/GetOrderDetails",
                data: "{strclass:'"+$('#ddlclass_order option:selected').text()+"',Ordered_date:'"+$('#txtdate')[0].value+"',isUpdated:'"+isUpdated+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                         if (isUpdated==1)
                         {
                            addTableRowOrder('#OrderTable', msg,1);
                         }
                         else                        
                            addTableRowOrder('#OrderTable', msg,0);
                    } 
                    else 
                    {
                        deleteRow('OrderTable', 0);
                        jAlert('Record not found', 'Information Message', function(r) { });

                    }
                },
                error: function()
                 {
                    jAlert('Loading Error', 'Error Message', function(r) {});
                }
              });
        }
        
        function addTableRowOrder(jQtable, msg,isUpdated) 
        {
      
            deleteRow('OrderTable');
           var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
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
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;      
                            case 2:
                                tds += "<td style='width:10%;'align='center' >";
                                 tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='center' >";
                                 tds += msg.d[z].Publication;
                                tds += "</td>";
                                break;
                           case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Rate;
                                tds += "</td>";
                                break;
                           case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                    if(msg.d[z].Name=="-")
                                    {
                                        tds +="-";
                                    }
                                    else{
                                        if(isUpdated==1){
                                            tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].Order_ID_wb + "_" +msg.d[z].Workbook_ID+"_" +"1"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;'/>";
                                        }
                                        else
                                        {
                                             tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].ID + "_" +msg.d[z].Workbook_ID+"_" +"1"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;' />";
                                        }
                                    }
                                tds += "</td>";
                                break;
                          case 6:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += "</td>";
                                break;
                          case 7:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].NoteBookName;
                                tds += "</td>";
                                break;
                          case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].page;
                                tds += "</td>";
                                break;
                          case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                    if(msg.d[z].NotebookRate=="-")
                                    {
                                        tds +="-";
                                    }
                                    else{
                                        var rate = parseInt(msg.d[z].NotebookRate);
                                        var quantity=parseInt(msg.d[z].Quantity);
                                        rate= parseFloat(rate/quantity);
                                        tds += rate;
                                    }
                               tds += "</td>";
                                break;
                          case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                    if(msg.d[z].Quantity=="-")
                                        {
                                            tds +="-";
                                        }
                                    else{
                                        if(isUpdated==1){
                                            tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].Order_ID_nb + "_" +msg.d[z].Notebook_ID+"_" +"2"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;' />";
                                        }
                                        else{
                                            tds += "<input name='quantity' id='txtQuantity" +"_" + msg.d[z].ID + "_" +msg.d[z].Notebook_ID+"_" +"2"+ "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' maxlength='4' style='width:50px;'/>";
                                        }
                                    }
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
         //add keydownenven to textbox
            $('#OrderTable input:text').each(function(index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
       
//       function funInsertCheck()
//       {
//               if ($('input[name=radiobutton2]:checked').val() == "5") {
//                   fnInsertUpdateOrder(0);
//                }
//                else if($('input[name=radiobutton2]:checked').val() == "6") {
//                   fnInsertUpdateOrder(1);
//                }
      // }
       function fnInsertUpdateOrder(isUpdated) 
       {
             if ($('#txtdate')[0].value == "") {
                jAlert('Please enter Date', 'Information Message', function(r) {
                    $('#txtdate').focus();
                });
                return;
             }
             else if ($('#txtbatchno_order')[0].value == "") {
                jAlert('Please enter Section code', 'Information Message', function(r) {
                    $('#txtbatchno_order').focus();
                });
                return;
             }
              else if($('#ddlclass_order option:selected').val()=="0"){
                    jAlert('Please Select the class ', 'Error Message', function(r) {
                         $('#ddlclass_order').focus(); 
                   });
                return;
            }
            var table = document.getElementById('OrderTable');
            var count = table.rows.length
            
           if (count == 1) {
                    alert('Please add course details.');
                    //$('#txtbatchno').focus();
             }
                    var result;
                    var rows = $('#OrderTable tr:gt(0)');
//                        if ($('input[name=radiobutton2]:checked').val() == "6")
//                            FunctionDeleteOrder();
                            
                        rows.each(function(index) 
                        {
                            var quantity,quantity_notebook;
                            $(this).children("td").each(function() 
                            {
                                if (this.childNodes.length > 0) {
                                    if (this.childNodes[0].type == "text") 
                                    {
                          //  alert(this.childNodes[0].value);
                            if (this.childNodes[0].name == "quantity")
                             {
                                notebook = this.childNodes[0].value;
                                var splitValue = this.childNodes[0].id.split('_');
                                if (notebook == "") {
                                    jAlert('Please enter the quantity', 'Information Message', function(r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                  }
                              }
                             
                   var ListDetails = [splitValue[1], splitValue[2],splitValue[3],notebook,$('#txtdate')[0].value,isUpdated];

                   var jsonText = JSON.stringify({ ilist: ListDetails });

                                $.ajax({
                                    type: "POST",
                                    data: jsonText,
                                    url: "booksetmaster.aspx/InsertupdateOrderDetails",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    async: false,
                                    success: function(msg) {
                                        result = msg.d;
                                    },
                                    error: function(msg) {
                                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                                            //ClearForm();
                                        });
                                        return;
                                   }
                                });
                       }
                    }
                });
            });
            //message
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Books details already exists.', 'Information Message', function(r) {
//                                $('#btnsubmit').prop('disabled', null);
//                                $('#txtcode').focus();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton1]:checked').val())
                            {
                                case "3":
                                    jAlert('Books details inserted.', 'Information Message', function(r) 
                                    {
                                        $('#btnsubmit_order').prop('disabled', 'disabled');
                                        $('#btndownload').prop('disabled', null)
  
                                    });
                                    break;
                                case "4":
                                    jAlert('Books details updated.', 'Information Message', function(r) {
                                       $('#btnsubmit_order').prop('disabled', 'disabled');
                                        $('#btndownload').prop('disabled', null)
                                    });
                                    break;
                                default:
                                    jAlert('Books details not updated.', 'Information Message', function(r) 
                                    {
                                        $('#btnsubmit_order').prop('disabled', null);
                                        $('#btndownload').prop('disabled', 'disabled');
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                            //$('#txtbatchno').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting course details', 'Error Message', function(r) {
                        //$('#txtbatchno').focus();
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                    //ClearForm();
                });
                return;
            }
        }
        
//        function FunctionDeleteOrder() {
//            $.ajax({
//                type: "POST",
//                url: "booksetMaster.aspx/FunctionDeleteOrder",
//                data: "{strclass:'"+$('#ddlclass_order option:selected').val()+"'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                async: false,
//                success: function(msg) {

//                },
//                error: function() {
//                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
//                     });
//                }
//            });
//        }
        function fnDownloadFile() {
            $.ajax({
                type: "POST",
                url: "booksetMaster.aspx/DownloadFile",
                data: "{strclass:'"+$('#ddlclass_order option:selected').val()+"',date:'"+$('#txtdate')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                
                success: function(msg) {
                        getExcelFile(0);
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { //$('#txtbatchno').focus();
                     });
                }
            });
        }
        
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;//encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='../reports/DownloadFileHandler.ashx?FileName=BookOrderDetails.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>

    <input type="hidden" id="hiddenNoteBookID" enableviewstate="true" />
    <input type="hidden" id="hiddenWorkBookID" enableviewstate="true" />
    <div class="form" id="dvform">
        <ul id="tabs">
            <li><a href="#Workbook">Work-Book Master</a></li>
            <li><a href="#Notebook">Note-Book Master </a></li>
            <li><a href="#Order_books">Order Books Master </a></li>
        </ul>
        <div id="Workbook" class="tab-section">
            <div class="header">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
            </div>
            <table class="data-table" width="100%" id="table1">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Section Code&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <table>
                            <tr>
                                <td class="Label" id="txtbatchfor">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass" onchange="fnGetExistingDetails()" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="plus" type="button" value="+&nbsp;" onclick=" addTableRow('#WorkBookTable',0);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('WorkBookTable',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table class="data-table" id="WorkBookTable">
                <tr>
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Subjects
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Work-Book Name
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Publication
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertWorkbook();" />
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="Notebook" class="tab-section" style="display: none">
            <div class="header">
                <input type="radio" value="3" id="rbtnew_notebook" checked="checked" class="inputRadio"
                    name="radiobutton1" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="4" id="rbtexisting_notebook" class="inputRadio" name="radiobutton1"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
            </div>
            <table class="data-table" width="100%" id="table2">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Section No/Code&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno_notebook" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <table>
                            <tr>
                                <td class="Label" id="Td1">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass_notebook" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="Button1" type="button" value="+&nbsp;" onclick="addTableRowNotebook('#NoteBookTable',0);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add subject details'
                            onmouseover='this.tiltle' />
                        <input id="Button2" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('NoteBookTable',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table class="data-table" id="NoteBookTable">
                <tr>
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Subject
                    </td>
                    <td class="Label" style="width: 20%;" align="center">
                        Note-Book Name
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Pages
                    </td>
                    <td class="Label" style="width: 5%;" align="left">
                        Quantity
                    </td>
                    <td class="Label" style="width: 5%;" align="left">
                        Rate
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnSubmit_NoteBook" value="Submit" type="button" onclick="fninsertNoteBook();" />
                        <input class="button" id="btnClear_NoteBook" value="Clear" type="button" onclick="OnRadioClick(rbtnew_notebook);" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="Order_books" class="tab-section" style="display: none">
            <div class="header">
                <%--<input type="radio" value="5" id="rbtnew_order" checked="checked" class="inputRadio"
                    name="radiobutton2" onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                <input type="radio" value="6" id="rbtexisting_order" class="inputRadio" name="radiobutton2"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION--%>
            </div>
            <table class="data-table" width="100%" id="table3">
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Date
                    </td>
                    <td>
                        <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 40%;">
                        Section No/Code&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbatchno_order" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" colspan="2">
                        <select id="ddlclass_order" style="width: 130px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
            </table>
            <table class="data-table" id="OrderTable">
                <tr>
                    <td class="Label" style="width: 5%;" align="center">
                        Sr
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Subjects
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Work-Book
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Publication
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Quantity
                    </td>
                    <td class="Label" style="width: 2%;" align="center">
                    </td>
                    <td class="Label" style="width: 10%;" align="center">
                        Note-Book
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Pages
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Rate
                    </td>
                    <td class="Label" style="width: 5%;" align="center">
                        Quantity
                    </td>
                </tr>
            </table>
            <table class="data-table">
                <tr>
                    <td align="center">
                        <input class="button" id="btnsubmit_order" value="Submit" type="button" onclick="fnInsertUpdateOrder(0);" />
                        <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                            onclick="fnDownloadFile()" />
                        <input class="button" id="Button4" value="Clear" type="button" onclick="OnRadioClick(1);" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
