<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentNotice.aspx.cs" Inherits="Reports_StudentNotice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--=============================================================javascript=================================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        fninsert($('input[name=Chknewupdate]:checked').val());
        //moti        
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';

        if (hiddenIsupdate != '') {
            debugger;
            //masterpage change
            $('.sms-head').hide();
            $('.navbar-inverse').hide();
            $('.abc').hide();
            $('.abc1').hide();
            $('#SpanTitle').hide();
            //end masterpage change
            $('.header').hide();
            $('.moti143').hide();
            $('#table1').hide();
            $('#btnclear').hide();
            $('#btnexit').hide();
            $('#btnSave').show();
            fninsert(hiddenIsupdate);
        }
        //end
    });   
    function OnRadioClick(ratio) {        
        if (ratio.value == "2")
        {
            deleteRow('autocompleteTable1');
            fninsert($('input[name=Chknewupdate]:checked').val());
            }
            else
        {
            fninsert($('input[name=Chknewupdate]:checked').val());
            }             
    }    
    function fninsert(moti) {
        debugger;
        $('#wait').show();
        $.ajax({
            type: "POST",
            data: "{Radio:'"+ moti +"'}",
            url: "StudentNotice.aspx/InsertUpdate",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable1');
                            addTableRow('#autocompleteTable1', msg);
                            $("#wait").hide();
                        }
                        else {
                            $("#wait").hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $("#autocompleteTable1").hide();
                            });
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                $("#wait").hide();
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
                var n = 12;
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
                            tds += "<td style='width:8%;'align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:8%;'align='center' >";                           
                            tds += msg.d[z].BatchCode;                           
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:7%;'align='center' >";                           
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:8%;'align='center' >";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += msg.d[z].Semester;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:15%;'align='center' >";
                            tds += msg.d[z].Note;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:15%;'align='center' >";
                            tds += msg.d[z].Subject;
                            tds += "</td>";
                            break;
                           
                        case 8:
                            if ($('input[name=Chknewupdate]:checked').val() == 2) {
                                tds += "<td style='width:7%;'align='center' >";
                                //tds += msg.d[z].subject1;
                                tds += "<a href='#' class='btn btn-success btn-xs' disabled='disabled'><b>Aprroved</b>&emsp;<span class='glyphicon glyphicon-ok'></span></a>"
                                tds += "</td>";
                            }
                            else
                            {
                                tds += "<td style='width:5%;' align='center'>";                               
                                // tds += "<input type='button' class='btn btn-success glow-on-hover' data-toggle='modal' id='Arvind' data-target='#Myheart' value='EDIT' onclick='Editmoti(" + msg.d[z].subject1 + ")'/>";
                                tds += "<a href='#' onclick='fnGetAprroved(" + msg.d[z].ID + ")' class='btn btn-success btn-xs'><b>Aprroved</b>&emsp;<span class='glyphicon glyphicon-remove'></span></a>"
                                tds += "</td>";
                            }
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
    function fnGetAprroved(Studentid) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{Studentid:'" + Studentid + "'}",
            url: "StudentNotice.aspx/GetAprroved",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null && msg != '' && msg != "null") {
                    if (msg.d.length > 0) {
                        $("#wait").hide();
                        jAlert('Approved  Notices Successful!', 'Information Message', function (r) {
                            //  window.location = '../Reports/StudentNotice.aspx';
                            fninsert($('input[name=Chknewupdate]:checked').val());
                        });
                    }
                    else {
                        $("#wait").hide();                         
                        jAlert('Something is wrong please try again', 'Information Message', function (r) {
                        });
                    }
                }
                else {
                    $("#wait").hide();
                    jAlert('Something is wrong please try again', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {                
                $("#wait").hide();
                jAlert('Operation not executed, contact to administrator..!', 'Error Message', function (r) {
                });
                return;
            }
        });
    }
</SCRIPT>
<%--=============================================================html=================================================================================--%>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Mobile App >>Unapproved/Approved Student Notices</span>
    <div class="header" style="padding-left: 0px; color: White;">
        <center>
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;Unapproved&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;Approved
        </center>
    </div>             
    <table class="data-table" id="autocompleteTable1" style="text-align: center;">
        <tr style="text-align: center; font-weight: bold; color: Blue;">
            <td>Sr No</td>
            <td>Date</td>
            <td>Section</td>
            <td>Standard</td>
            <td>Division</td>
            <td>Student Code</td>
            <td>Notice</td>
            <td>Subject</td>
            <td>Status</td>
        </tr>
    </table>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>

