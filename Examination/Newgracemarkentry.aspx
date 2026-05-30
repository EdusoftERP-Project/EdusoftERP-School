
<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Newgracemarkentry.aspx.cs" Inherits="Entry_Newgracemarkentry" %>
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
    </style>
      <script language="javascript" type="text/javascript">
      $(document).ready(function () {
         $('#wait').hide();  
         debugger;
     
         $('#ddlsemester').bind("change", function () {
         debugger;
                if ($(this).val() != "0") {
                   GetSubject();
                     $("#tbl_data").empty();
                }
            });
          $('#txtstudent').bind('keydown', function (e) {
    var key = e.which;
    if (key == 13) {
      fngetdata();
    }
    else
                    {
                     $("#tbl_data").empty();
                    } 
  
  });
              $('#ddlclass').bind("change", function () {
                  debugger;
                if ($(this).val() != "0") {
                 
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                     // GetSubject();
                }
            });

          fngetbatchcode("3");

            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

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

               $('#ddldivision').bind("change", function () {
         debugger;
                if ($(this).val() != "0") {
                     fngetsem1();
                 
                     $("#tbl_data").empty();
                }
            });
         
        });

  function fngetsem1() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Newgracemarkentry.aspx/fngetsem_",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Div:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
debugger;
                    if (msg.d.length > 0 ) {
                        $('#ddlsemester').children('option').remove();
                                            $("#ddlsemester").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='"+msg.d[i].ID+"'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }
                      
                    }
                    else{
                        jAlert('Please insert marks on the marks entry page and then apply Greece marks.', 'Alert', function (r) {
                            });

                        }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }

 //function fngetbatchcode() {
 //               debugger;
 //               $('#wait').show();
 //               $.ajax({
 //                   type: "POST",
 //                   url: "Newgracemarkentry.aspx/GetBatchcodemaster",
 //                   data: "{}",
 //                   contentType: "application/json; charset=utf-8",
 //                   dataType: "json",
 //                   success: function (msg) {
                      
 //                           if (msg.d.length > 0 || msg.d[0] != "") {
 //                               $('#ddlbatch').children('option').remove();
 //                               //                            $("#ddlbatch").append('<option value="0">Select</option>');
 //                               $("#ddlbatch").append('<option value="0">SELECT</option>');
 //                               for (var i = 0; i < msg.d.length; i++) {
 //                                   $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
 //                               }
 //                           }
                 
                        
 //                       $('#wait').hide();
 //                   },
 //                   error: function (msg) {
 //                       jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

 //                       });
 //                       $('#wait').hide();
 //                       return;
 //                   }
 //               });
 //           }

 function GetSubject() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "marksentry.aspx/GetSubjectType",
		    data: "{Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {
//		            jAlert('select standard', 'Error Message', function (r) {
//		                $('#ddlsubjectCode').focus();
//		            });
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

 function fngetdata() {
                debugger;
                 if ($('#ddlbatch option:selected').val() == "1") {
                    jAlert('Please select section', 'Information Message', function (r) {

                        $('#ddlbatch').focus();
                       
                    });
                    return;
                }
                 if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select Standard', 'Information Message', function (r) {

                        $('#ddlclass').focus();
                       
                    });
                    return;
                }
                 if ($('#ddldivision option:selected').val() == "0") {
                    jAlert('Please select Deivision', 'Information Message', function (r) {

                        $('#ddldivision').focus();
                       
                    });
                    return;
                }
                 if ($('#ddlsubjectCode option:selected').val() == "0") {
                    jAlert('Please select Subject', 'Information Message', function (r) {

                        $('#ddlsubjectCode').focus();
                       
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    url: "Newgracemarkentry.aspx/getdata",
                    data: "{ ClassID:'" + $('#ddlclass option:selected').val() + "', Semester:" + $('#ddlsemester option:selected').val() + ",  SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',  Division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudent')[0].value + "'}",

                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            debugger;


                            $("#tbl_data").empty();
                            $('#tbl_data').append(msg.d[0].Name);
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function (r) { $('#txtfeetype').focus(); });

                        }
                    },

                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }

 function validateInput(input,maxmarks,marks) {
   debugger;  

               const number = Number(input.value.toUpperCase());
               input.value=number;
               if(input.value.length> (maxmarks-marks).toString().length)
                    input.value = '0'; 

                if (isNaN(number) || number < -1 || number > (maxmarks-marks)) {
                    if (!/^(A0-9]{3})$/.test(input.value.toUpperCase())) {
                input.value = '0'; }
                  
                  } 
                 else{
     var table = document.getElementById('tbl_data');

  var rowLength = table.rows.length;

          for(var i=2; i<=rowLength; i++){
             var row = table.rows[i];

                var total=0;
                var cellLength = row.cells.length;
              for(var y=3; y<cellLength; y++){
             var cell = row.cells[y];
                    if(cell.children[0].className=='standard_seq')
                   total += parseFloat(cell.children[0].value)+parseFloat(cell.children[2].value);
               }
               $('#txttotal_'+(i-1)).val(total);
          
             }
            }
           }


 function fn_insertmarks(event,ids,marks,maxmarks,examid,studentcode,roll,year) {
        debugger;   
                 




         var key = event.which;
    if (key == 13|| key == 9|| key == 11) { 
    
    

       
    
    
        
    if(marks>maxmarks)
    {

      jAlert('Enter Marks less than or equal to :-'+maxmarks+'', 'Information Message', function (r) {
      debugger;
        $('#' + ids + '')[0].value = "0";
       $('#'+ids).focus();   

        });
    } 
    else{

      var inputVal = marks; 
                 if(inputVal=="0")
                    return;

                var gfg = $.isNumeric(inputVal); 
                  
                if (gfg || marks.toLocaleUpperCase()==="A") { 
                debugger;
                 $.ajax({


   type:"POST",
  url: "Newgracemarkentry.aspx/insertmarks",

 data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",ExamID:'" + examid + "',studentCode:'" + studentcode+ "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',marks:'"+marks+"',roll:'"+roll+"',year:'"+year+"'}",
contentType:"application/json; charset=utf-8",
dataType:"json",
 success: function (msg) {
  
              $('#'+ids).css({
                  "background-color": "#abffd0"
              });
     $('#' + ids).focusNextInputField();
             
},
 error: function (msg) {
}
   });
              
                } 
                else { 
                debugger
                 jAlert('Enter Only Marks OR "A"', 'Information Message', function (r) {
                  $('#' + ids + '')[0].value = "";
              $('#'+ids).focus();   
                     });
                   
                }   

   
   
  
    
    }       

            }     

     

        }

      </script>
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        EXAMINATION >> Grace Mark Entry For Result Secondary Marks </span>--%>


    <div class="header" style="padding-left: 0%;">
        <table style="font-size: 16px;" align="center">
            </table>
    </div>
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

            </tr>
                

             <tr>
               

                <td class="Label" align="right" style="width: 15px;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                  <td class="Label" align="right">
                    Student For&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 135px" value="YYY" />
                </td>


            </tr>
        

             <tr>
              
              
                <td class="Label" align="right" style="width: 15%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                     <select class="form-control input-sm" id="ddlsemester" style="width: 140px;" onchange="fnClearsubjectocde();">
                        <option value="0">SELECT</option>
                       
                    </select>
                </td>

                <td class="Label" align="right" style="width: 15px;">
                    Subject&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                   
                    <select id="ddlsubjectCode" style="width: 135px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td colspan="4" align="center">
            <span style="color:Red; font-weight:bold;">Note :Press Enter key After Enter The Value.&emsp;&emsp;</span>
            </td>
            </tr>
        
        </table>

             <table  id="tbl_data" class="data-table"  style="width: 90%">
    <%--<tr><td>data</td></tr>--%>
    
    </table>
        </div>
</asp:Content>