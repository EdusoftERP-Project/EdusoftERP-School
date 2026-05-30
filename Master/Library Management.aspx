<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Library Management.aspx.cs" Inherits="Reports_Library_Management" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtenddate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            $('#autocompleteTable').hide();
            $('#latereturn').hide();
            $('#returntable').hide();
            $('#destroyedbook').hide();
        });




        function radiocheck(ratio) {
        debugger
            if (ratio.value == 1) {
                $('#autocompleteTable').show();
                $('#latereturn').hide();
                $('#returntable').hide();
                $('#destroyedbook').hide();

            }
            else if (ratio.value == 2) {
                $('#autocompleteTable').hide();
                $('#latereturn').hide();
                $('#returntable').show();
                $('#destroyedbook').hide();

            }
            else if (ratio.value == 3) {
                $('#autocompleteTable').hide();
                $('#latereturn').show();
                $('#returntable').hide();
                $('#destroyedbook').hide();

            }

            else if (ratio.value == 4) {
                $('#autocompleteTable').hide();
                $('#latereturn').hide();
                $('#returntable').hide();
                $('#destroyedbook').show();
                $('#txtbatchno').hide();
                $('#txtstudent').hide();
                $('#batch').hide();
                $('#student').hide();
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


        function fngetdata() {
            debugger;

            $('#latereturn').hide();
            $('#returntable').hide();
            var returns="";
            if($('input[name=menu]:checked').val()=="1")
            returns="Library%20Management.aspx/Getbookdetails";
            else if($('input[name=menu]:checked').val()=="2")
                returns = "Library%20Management.aspx/Getbookdetail12";
            else if ($('input[name=menu]:checked').val() == "3")
                returns = "Library%20Management.aspx/Getbookdetail23";
            else if ($('input[name=menu]:checked').val() == "4")
                returns = "Library%20Management.aspx/Getbookdetail24";

            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',isreturned:'" + $('input[name=menu]:checked').val() + "'}",
                url: returns,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {

                                if ($('input[name=menu]:checked').val() == "1") {
                                    $("#autocompleteTable").show();
                                    addTableRow('#autocompleteTable', msg);
                                    $('#btndownload').attr('disabled', false);
                                    $('#btnview').attr('disabled', false);
                                }

                                if ($('input[name=menu]:checked').val() == "2") {
                                    $('#returntable').show();
                                    addTableRowreturn('#returntable', msg);
                                    $('#btndownload').attr('disabled', false);
                                }


                                if ($('input[name=menu]:checked').val() == "3") {
                                    $('#latereturn').show();
                                    addTableRowlateReturn('#latereturn', msg);
                                    $('#btndownload').attr('disabled', false);
                                }


                                if ($('input[name=menu]:checked').val() == "4") {
                                    $('#destroyedbook').show();
                                    Addtabledestroyed('#destroyedbook', msg);
                                    $('#btndownload').attr('disabled', false);
                                }



                            }
                            else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }



        function addTableRow(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
                            //                            case 7:  
                            //                                tds += "<td style='width:5%;'align='center' >";  
                            //                                tds += msg.d[z].ReceiptNo;  
                            //                                tds += "</td>";  
                            //                                break;      
                            case 6:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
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


        //retunrbook

        function addTableRowreturn(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
                            //                            case 7:   
                            //                                tds += "<td style='width:5%;'align='center' >";   
                            //                                tds += msg.d[z].ReceiptNo;   
                            //                                tds += "</td>";   
                            //                                break;       
//                            case 6:
//                                tds += "<td style='width:7%;'align='left' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;
                            case 6:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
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



        //Late Return book



        function addTableRowlateReturn(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
//                            case 6:    
//                               tds += "<td style='width:5%;'align='center' >";    
//                               tds += msg.d[z].ReceiptNo;    
//                               tds += "</td>";    
//                               break;        
                               case 6: 
                               tds += "<td style='width:7%;'align='left' >"; 
                               tds += msg.d[z].Date; 
                               tds += "</td>"; 
                               break; 
                            case 7:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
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



        //destroyed


        function Addtabledestroyed(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                                         break;    
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookName
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Remark1;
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

        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
            deleteRow('accountLink');
        }




        function ShowmodaldialogueBox() {
            debugger;
            var display = "";
            if ($('input[name=menu]:checked').val() == "1") 
                display = "Library%20Management.aspx/ViewFile";
            

            else if($('input[name=menu]:checked').val() == "2") 
                display = "Library%20Management.aspx/ViewFile1";
            

            else if($('input[name=menu]:checked').val() == "3")
                display = "Library%20Management.aspx/ViewFile2";

            else if ($('input[name=menu]:checked').val() == "4")
                display = "Library%20Management.aspx/viewfile4";


            $.ajax({
                type: "POST",
                url: display,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
//                    if ($('input[name=menu]:checked').val() == "1") {
                        window.open('../Reports/ReportViewer.aspx?filename=Library Management.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
////                    }
//                    if ($('input[name=menu]:checked').val() == "2") {
//                    
//                        window.open('ReportViewer.aspx?filename=Library Management.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

//                    }
//                    if ($('input[name=menu]:checked').val() == "3") {
//                        window.open('ReportViewer.aspx?FileName=Library Management.html', null, 'status:no;dialogWidth:1024px;dialogheight:700px;dialoghide=true;help:no;scroll:yes');
//                    }


                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        


    </script>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rdoborrowedbook" class="inputRadio" checked="checked"
            name="menu" onclick="radiocheck(this)" />
        &nbsp;&nbsp;Borrowed Book&nbsp;&nbsp;
        <input type="radio" value="2" id="returnbook" class="inputRadio" name="menu" onclick="radiocheck(this)" />Return
        book &nbsp;&nbsp
        <input type="radio" value="3" id="rbtcomputer" class="inputRadio" name="menu" onclick="radiocheck(this)" />&nbsp;&nbsp;Late
        Return book
         <input type="radio" value="4" id="rbtdestroyed" class="inputRadio" name="menu" onclick="radiocheck(this)" />&nbsp;&nbsp;Destroyed
         book


    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 133px" />
                </td>
                <td class="Label" align="right" style="width: 13%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" id="batch" align="right">
                    &nbsp;Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px" />
            </tr>
            <tr>
                <td class="Label" id="student" align="right">
                    &nbsp;Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px" />
                </td>
                <td align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                   <%-- <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='Downloadfile.aspx?Heading=Library Management Register'" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 8%;">
                    STD
                </td>
                <td style="width: 7%;">
                    Roll No
                    </td>
                    <td style="width: 10%;">
                        Book Name
                    </td>
                    <td style="width: 15%;">
                        Author
                    </td>
                    <td style="width: 7%;">
                        Issue Date
                    </td>
                    <td style="width: 7%;">
                        Due Date
                    </td>
                    <td style="width: 10%;">
                      Issued_By
                    </td>
            </tr>
        </table>
        <table id="returntable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 8%;">
                    STD
                </td>
                <td style="width: 7%;">
                    Roll No
                </td>
                <td style="width: 10%;">
                    Book Name
                </td>
                <td style="width: 15%;">
                    Author
                </td>
                <td style="width: 7%;">
                Return Date
                </td>
                <td style="width: 7%;">
                Collected By
                </td>
                
            </tr>
        </table>


          <table id="latereturn" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 8%;">
                    STD
                </td>
                <td style="width: 7%;">
                    Roll No
                </td>
                <td style="width: 10%;">
                    Book Name
                </td>
                <td style="width: 15%;">
                    Author
                </td>
                <td style="width: 7%;">
                 Due Date  
                </td>
                <td style="width: 7%;">
                Return Date
                </td>
               <td style="width: 7%;">
               Fine For Late Return
                </td>

                
            </tr>

        </table>
         <table id="destroyedbook" class="data-table" style="width: 100%;">
         <tr>
         <td style="width: 7%;">
         Sr No
         </td>
          <td style="width: 7%;">
          Book Category
          </td>
          <td style="width: 7%;">
          Book Title
          </td>
          <td style="width: 7%;">
        Quantitty
          </td>
          <td>
          Remark
          </td>

          </tr>
         

         </table>



    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                   <%-- <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />--%>
                </td>
                <td>
                    &nbsp;&nbsp;
                   <%-- <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />--%>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
