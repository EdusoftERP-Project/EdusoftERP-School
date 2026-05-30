<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="subject_master_update.aspx.cs" Inherits="Master_subject_master_update"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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

         body {
            margin: 0;
            font-family: 'Verdana', sans-serif;
            background-color: #f4f4f4; /* Light background for better contrast */
        }

        #Examwait {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            display: none; /* Initially hidden */
            z-index: 1000; /* Ensure it’s on top of other content */
        }

        .modal-content {
            text-align: center;
            width: 300px;
            height: 160px;
            font-family: 'Verdana', sans-serif;
            color: #ffffff;
            background: linear-gradient(135deg, #4A90E2, #50E3C2);
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            position: relative;
            animation: fadeIn 0.5s ease-in-out;
        }

        .loader-container {
            display: flex;
            align-items: center;
            justify-content: center;
            height: 100%;
            width: 100%;
            position: absolute;
            top: 0;
            left: 0;
            z-index: 0;
        }

        .loader {
            border: 8px solid rgba(255, 255, 255, 0.2);
            border-left: 8px solid #ffffff;
            border-radius: 50%;
            width: 125px;
            height: 125px;
            animation: spin 1s linear infinite;
            position: relative;
        }

        .inner-circle {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 20px;
            height: 20px;
            background-color: #ffffff;
            border-radius: 50%;
        }

        #textexam {
            font-size: 35px;
            color: #ffffff;
            position: relative;
            z-index: 1;
            margin-top: 32px;
        }

        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }

        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }
    </style>
    <script language="javascript" type="text/javascript">
       $(document).ready(function () {
         $('#wait').hide(); 

           debugger;
           $('#ddlsemester').bind('change', function () {
               $("#tbl_data").empty();

           });
        $('#subject_count').on('keyup', function (e) {
                debugger;
                var key = e.which;
                var subject = "";
                    subject = $('#' + e.target.id + '')[0].value;
                if (key == 13) { 
               GetSubject(subject);

                }
            });
            
        
                         $('#ddlclass').bind("change", function () {
                 if ($(this).val() != "0") {
                              fngetsem_(); 
                 }
             });
       
            

 
      
     







            fngetbatchcode("3");

            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                debugger;
                    ///fngetStandard($('#ddlbatch option:selected').text());
                    fnget_standard_for_coursemaster();

                }

            });



               $('#ddlsubjectCode').bind('change', function () {
                if ($(this).val() != "0") {

                fngetdata();


                }
                else{
                   $("#tbl_data").empty();
                }
            });





        });

          function markscount(exam,subject,marks,totalAB,totalA,totalB,type,id) {
           debugger;
           var gross=0;
           if(type=="A")
           {
            $('#'+totalA+'')[0].value=0;
              var total_marks=0
            $('.test_headrname_A'+ subject + '').each(function () {
            debugger;
         
     
      remark =$(this)[0].value ;
      
      if(remark=='NAA')
      {
      
      }
      else
      {
      debugger;
      //// total_marks+=parseInt(remark);

       var inputVal = $(this).val(); 
                var gfg = $.isNumeric(inputVal); 
                  if ((gfg && parseInt($(this).val())>0)||$(this).val()=="" ||$(this).val()=="0") { 
                   total_marks += +$(this).val()
                  }
                  else
                  {
                 
                   jAlert('Please Enter Valid Marks', 'Error Message', function (r) {
                    $('#'+id+'')[0].value="NAA";
                       $('#'+id).focus();   
                    ///markscount(exam,subject,marks,totalAB,totalA,totalB,type,id);
                });
                  }
      
      
      }

   
      });
      debugger;
      $('#'+totalA+'')[0].value=total_marks;

      gross=parseInt( $('#'+totalA+'')[0].value)+parseInt( $('#'+totalB+'')[0].value);
       $('#'+totalAB+'')[0].value=gross;
           }
           else{
            $('#'+totalB+'')[0].value=0;
              var total_marks=0;
              $('.test_headrname_B'+ subject + '').each(function () {
            debugger;
         
     
      remark =$(this)[0].value ;
      
      if(remark=='NAA')
      {
      
      }
      else
      {
      debugger;
      //// total_marks+=parseInt(remark);
      //// total_marks += +$(this).val()
       var inputVal = $(this).val(); 
                var gfg = $.isNumeric(inputVal); 
                  if ((gfg && parseInt($(this).val())>0)||$(this).val()=="" ||$(this).val()=="0") { 
                   total_marks += +$(this).val()
                  }
                  else
                  {
                 
                   jAlert('Please Enter Valid Marks', 'Error Message', function (r) {
                    $('#'+id+'')[0].value="NAA";
                       $('#'+id).focus();   
                    ///markscount(exam,subject,marks,totalAB,totalA,totalB,type,id);
                });
                  }
      }

   
      });
      debugger;
      $('#'+totalB+'')[0].value=total_marks;
        gross=parseInt( $('#'+totalA+'')[0].value)+parseInt( $('#'+totalB+'')[0].value);
       $('#'+totalAB+'')[0].value=gross;
           }
            

   
            if (subject < 9)
       return "0" + subject;
   else
       return subject;
       debugger;
           }
         function fnget_standard_for_coursemaster() {
        debugger;
        $.ajax({
            type: "POST",
             url: "subject_master_update.aspx/fnget_standard_for_coursemaster",
          
            data: "{ batchcode:'"+$('#ddlbatch option:selected').val()+"'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlclass").empty();
                $("#ddlclass").append("<option value='0'>SELECT</option>");
                for (var i = 0; i < msg.d.length; i++) {
                    $("#ddlclass").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                }
            },
            error: function (msg) {
                jAlert('create subject', 'Error Message', function (r) {
                });
            }


        });
    }
       







       
       
        
       
        
         function fnkeydown(monthnumber) {
        debugger;
        var id = "";
        id = '#text_' + monthnumber + '';
        $(id).on('keydown', function (e) {
     
            var key = e.which;
            var id = e.target.id;
            if (key == 13) {
                fnisertdata(days, monthnumber);

            }
       });
    }
       
       
      
        

       
       
        function fnkeydown(control) {
      
            $(control).bind('keydown', function (e) {
             
                var key = e.which;
                if (key != 13) {
                    if ((key >= 96 && key <= 105) || (key >= 48 && key <= 57) || (key == 9) || (key == 65) || (key == 83) || (key == 8)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    if (onblurcheckvalue(control)) {
                 
                        var splitValue = control.id.split('_');
                        if (control.value != "") {
                            CountTotal(splitValue);
                            fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                        }
                    }
                    else
                        return false;
                }
            });
        }
        function keypress(control) {
            debugger;
            $(control).bind('keyup', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "")
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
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

        
        function funcheckall(control) {
            debugger;
            for (var i = 1; i < 12; i++) {
                var checkbox = $('#Checkbox' + i)[0];
                if (checkbox != null) {
                    if (control.checked == true)
                        checkbox.checked = true;
                    else
                        checkbox.checked = false;
                }
            }
        }

         function validateInput(input,maxmarks) {
   debugger;  

               const number = Number(input.value.toUpperCase());
               input.value=number;
               if(input.value.length> maxmarks.value.toString().length)
                    input.value = '0'; 

                if (isNaN(number) || number < -1 || number > maxmarks.value) {
                    if (!/^(A0-9]{3})$/.test(input.value.toUpperCase())) {
                input.value = '0'; }
                  
                  } 
           }

 




        function submitdata(year) {
            debugger;
            const CourseList = fngetlist(year);
            var jsonText = JSON.stringify({ Course: CourseList });
            debugger;
            $.ajax
                ({
                    type: "POST",
                    url: "subject_master_update.aspx/insertmarks",
                    data: jsonText,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            $('#Examwait').hide();
                            jAlert(' ✅ SUBJECT MASTER CREATED ', ' 🎉 SUCCESS 🎉', function (r) {

                            });
                            return;
                        }
                        else {

                            return;
                        }
                    },
                    error: function (msg) {
                        $('#Examwait').hide();

                    }
                });

        }




        function fngetlist(year) {
            debugger;
            $('#Examwait').show();
            $('#submit_tr').hide();
            const dataList = [];
            var table = document.getElementById('tbl_data');

            var rowLength = table.rows.length;

            for (var i = 0; i < rowLength; i += 1) {
                var row = table.rows[i];

                if (row.className == "subjectrow") {

                    var Mytotal = 0;
                    var subjectcode = "";
                    var subjectname = "";


                    var cellLength = row.cells.length;
                    for (var y = 0; y < cellLength; y += 1) {
                        var cell = row.cells[y];

                        var examid = "";
                        var marks = "";
                        if (y == 0) {

                            subjectcode = cell.innerHTML;
                            subjectcode = cell.firstChild.value
                        }
                        else if (y == 1) {

                            subjectname = cell.firstChild.value;
                        }
                        else if (y == 11 || y == 16) {
                        }
                        else {

                            if (cell.firstChild.classList[0] == "exam") {
                                examid = cell.firstChild.name;
                                marks = cell.firstChild.value;
                                var MinMarks = 0;
                                if (examid <= 15)
                                    MinMarks = row.cells[11].firstChild.value;
                                else
                                    MinMarks = row.cells[16].firstChild.value;
                                debugger;

                                const obj = {
                                    batchcode: $('#ddlbatch option:selected').val(),
                                    strclass: $('#ddlclass option:selected').val(),
                                    subjectcode: subjectcode,
                                    subjectname: subjectname,
                                    examid: examid,
                                    marks: marks,
                                    year: year,
                                    MinMarks: row.cells[16].firstChild.value,
                                    sem: $('#ddlsemester option:selected').val()
                                };
                                dataList.push(obj);

                            }
                        }
                    }
                }
            }

            debugger;
            return dataList;
        }

       function markscount_(subject,total,totalAB) {
        debugger;
          let total_marks=0  ;
        $('.test_headrname_'+ subject + '').each(function () {
            debugger;
             ////remark =$(this)[0].value ;
       let installment = 0;
      if($(this)[0].value=='NAA')
      {
      
      }
      else
      {
      debugger;
       total_marks+=parseInt($(this)[0].value);
      
      }
            });

             $('#'+total+'')[0].value=total_marks;
       }
           
           function fngetsem_() {
            debugger;
            $.ajax({
                type: "POST",
                url: "subject_master_update.aspx/fngetsem_",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                        //                        $("#ddlbatch").append('<option value="0">Select</option>');
                        $("#ddlsemester").append("<option >SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        function GetSubject() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "subject_master_update.aspx/GetSubjectType",
		   data: "{strclass:'" + $('#ddlclass option:selected').val() + "',sem:'" + $('#ddlsemester option:selected').val() + "'}",
           // data: "{strclass:'" + $('#ddlclass option:selected').val() + "',subject_count:'"+subject+"'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
                
                  $("#tbl_data").empty();
                    $('#tbl_data').append(msg.d[0].Name);



		           
		        }
		        else {
		            jAlert('Marks Entry already Done', 'Error Message', function (r) {
		              
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }
             
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Examination >> Update Subject</span>--%>

  
    <div class="form">
       

        <table width="100%" id="table1" class="data-table">
         <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Section&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td1" colspan="2">
                </td>
            </tr>
        
        
        <tr>
                <td class="Label" align="right" style="width: 35%;">
                  
                     Section&nbsp;
                </td>
                <td style="width: 15%;">
                 
                         <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>


                 <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                     <select id="ddlclass" style="width: 135px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                 <td class="Label" align="right" style="width: 35%;">
                  
                     Semester&nbsp;
                </td>
                <td style="width: 15%;">
                 
                         <select id="ddlsemester" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
               
            
               
      <tr align="center" >
      <td colspan="8">
      
      <input  class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="GetSubject()" />
           
      </td>
      </tr>
                
                 
           
    
        </table>





     
    </div>
    <div>      
     <table  id="tbl_data" class="data-table"  style="width: 100%">
 
    
    </table>
    
    
    </div>


        <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 52%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>

      <div id="Examwait">
    <div class="modal-content">
        <!-- Loader -->
        <div class="loader-container">
            <div class="loader">
               
            </div>
        </div>
   
        <div id="textexam">
           Please Wait..
        </div>
    </div>
</div>
</asp:Content>
