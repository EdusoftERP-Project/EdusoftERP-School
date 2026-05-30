<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PrePrimaryCourseMaster.aspx.cs" Inherits="Master_PrePrimaryCourseMaster"
     %>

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
            .style1
            {
                font-size: 0.9em;
                color: #000000;
                font-family: Verdana;
                font-style: normal;
                line-height: normal;
                font-variant: normal;
                text-transform: none;
                width: 297px;
            }
            .sty1
            {
                 font-family: Book Antiqua;
                 color:Blue;
                
                }
                .sty2
                {
                     font-family: Book Antiqua;
                 color:Blue;
                 font-weight:bolder;
                    
                    }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            $('#wait').hide();
            //            GetMenusDetails();
            //		$('#ddlclass').focus();
            $('#ddlsemester').prop('disabled', 'disabled');
            $('#btndownload').hide();
            //   $('#ddlbatch').prop('disabled', 'disabled');
            fngetbatchcodes("1");
            var Controlarr = new Array("#btnsubmit", "rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            $('#plus').prop('disabled', null);
            $('#minus').prop('disabled', null);
            //		fngetStandard($('#ddlbatch option:selected').text());

            $('#ddlclass').bind("change", function () {
                deleteRow('CodeTable', 0);
                if ($(this).val() != "0") {
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        addTableRow('#CodeTable', 0);
                      //  fnGetExistingDetails11();

                    }
                    if ($('input[name=radiobutton]:checked').val() == "2")
                    { fnGetExistingDetails(); }
                }
            });
            $('#ddlsemester').bind('change', function () {
                deleteRow('CodeTable', 0);
                $('#ddlclass').focus();
                if ($('input[name=radiobutton]:checked').val() == "2")
                    fnGetExistingDetails();
            });
            $('#ddlclass').focus();
            $('#ddlclass').bind('change', function () {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fngetsubject();
                }
            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
        });

		function fngetsubject() {
		    debugger;
		    $.ajax({
		        type: "POST",
		        url: "PrimaryCourseMaster.aspx/getsubject",
		        data: "{batch:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').text() + "'}",
		        contentType: "application/json; charset=utf-8",
		        dataType: "json",
		        success: function (msg) {
		            debugger;
		            if (msg.d == "3") {
		                $('#rbtnew').attr('disabled', true);
		                $('#rbtexisting').attr('checked', 'checked');
		                fngetbatchcodes("1");
		                $('#plus').prop('disabled', 'disabled');
		                $('#ddlsemester').prop('disabled', null);
		                $('#minus').prop('disabled', 'disabled');
		                $('#btnsubmit')[0].value = "Update";
		                $('#ddlclass').get(0).options.length = 0
		                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
		                $('#ddlclass').focus();
		                deleteRow('CodeTable', 0);




		            }
		            else {

		                $('#rbtnew').attr('checked', 'checked');
		                $('#rbtexisting').prop('checked', null);

		                $('#plus').prop('disabled', false);
		                $('#ddlsemester').prop('disabled', 'disabled');
		                $('#minus').prop('disabled', false);
		                $('#btnsubmit')[0].value = "Submit";

		                deleteRow('CodeTable', 0);

		                $('#btnsubmit').prop('disabled', null);
		                
		                addTableRow('#CodeTable', 0);

		            }
		        },
		        error: function (msg) {
		            jAlert('Loading Error', 'Information Message', function (r) { });
		        }
		    });
		}
	function OnRadioClick(ratio) 
	{           
		deleteRow('CodeTable', 0);
        $('#plus').prop('disabled',null);
		$('#minus').prop('disabled',null);
		fngetbatchcodes("1");
		$('#ddlsemester').val("3");
		$('#ddlsemester').prop('disabled','disabled');
		var Access = '<%= Session["Access"] %>';
		 if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
			$('#btnsubmit').prop('disabled',null);                    
		$('#btndownload').attr('disabled', 'disabled');
		if (ratio.value == "2") 
		{          
			
			$('#rbtexisting').attr('checked', 'checked');
			$('#rbtnew').prop('checked', null);
			$('#btnsubmit')[0].value = "Update";
			$('#ddlsemester').prop('disabled',null);
			$('#ddlclass').get(0).options.length = 0;
			$('#ddlclass').get(0).options[0] = new Option("Select", "0");
			fngetbatchcodes("1");
			$('#btndownload').hide();         
			$('#plus').prop('disabled','disabled');
		    $('#minus').prop('disabled','disabled');     
			$('#ddlbatch').val("0");
		}
		else 
		{
			$('#btnsubmit')[0].value = "Submit";
			$('#rbtnew').attr('checked', 'checked');
			$('#rbtexisting').prop('checked', null);
			$('#btndownload').hide();
			$('#ddlclass').get(0).options.length=0
			$('#ddlclass').get(0).options[0] = new Option("Select", "0"); 
		}
        $('#ddlclass').focus();
    }
    function fnGetExistingDetails() {
        debugger;

        $('#wait').show();
//	    if($('#ddlbatch option:selected').val() !="0" )
//	    {
//			if($('#ddlclass option:selected').text()=="0"){
//				jAlert('Please select class.', 'Error Message', function(r) 
//				{
//				});
//				return;
        //			}





        if ($('input[name=radiobutton]:checked').val() == "2") {
            $('#ddlclass').focus();

//            if ($('#ddlclass option:selected').val() == "0") {
//                jAlert('Please select class.', 'Information Message', function (r) {
//                    $('#ddlclass').focus();
//                });
//                return;
//            }

            jAlert('You cannot add new subject in updation.', 'Information Message', function (r) {
            });

			$.ajax({
			    type: "POST",
			    url: "PrePrimaryCourseMaster.aspx/GetExistingCourseDetails",
			    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').text() + "'}",
			    contentType: "application/json; charset=utf-8",
			    dataType: "json",
			    success: function (msg) {
			        debugger;
			        if (msg.d.length > 0) {
			            $('#wait').hide();
			            addTableRowwithvalue('#CodeTable', msg);
			            $('#btndownload').prop('disabled', null);
			        } else {
			            deleteRow('CodeTable', 0);
			            $('#wait').hide();
			            jAlert('Record not found', 'Information Message', function (r) { //$('#txtbatchno').focus();
			            });

			        }
			    },
			    error: function () {
			        $('#wait').hide();
			        jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
			    }
			});
		}
}




function fnGetExistingDetails11(classs, batch, semester) {
    debugger;
    $.ajax({
        type: "POST",
        url: "PrePrimaryCourseMaster.aspx/FunctionDelete1",
        data: "{BatchCode:'" + batch + "',Semester:'" + semester + "',strclass:'" + classs + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (msg) {
            debugger;
            $('#shiva')[0].value = msg.d;
        },
        error: function () {
            jAlert('Loading Error', 'Error Message', function (r) {
                //$('#txtbatchno').focus();
            });
        }
    });
}
	function FunctionDelete() 
	{
		$.ajax({
			type: "POST",
			url: "PrePrimaryCourseMaster.aspx/FunctionDelete",
			data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'"+$('#ddlclass option:selected').text()+"'}",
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
	function fninsertcourse() {
	    debugger;

	    $('#wait').show();
		var table = document.getElementById('CodeTable');
		var count = table.rows.length
		 if ($('#ddlbatch option:selected').val() == "0") {
		     jAlert('Please select Section', 'Information Message', function (r) {
				$('#ddlclass').focus();
			});
			return;
           }

		if($('#ddlclass option:selected').text()=="0")
		{
			jAlert('Please select class.', 'Information Message', function(r) 
			{
			});
			return;
		}
		if (count == 1) 
		{
			alert('Please add course details.');
			return;
		}
		var result;
		var rows = $('#CodeTable tr:gt(0)');

		var rows11 = fnGetExistingDetails11($('#ddlclass option:selected').text(), $('#ddlbatch option:selected').val(), $('#ddlsemester option:selected').val());

		var addd = $('#shiva')[0].value;
		if (addd == "1") {
		    if ($('input[name=radiobutton]:checked').val() == "1")
		    //	FunctionDelete();

		        rows.each(function (index) {
		            var cd = "", code = "", ddomin = "", ddomax = "", ssmin = "", ssmax = "", utmin = "", utmax = "", projmin = "", projmax = "", pracmin = "", pracmax = "", wrtmin = "", wrtmax = "", oralmin = "", oralmax = "0";
		            $(this).children("td").each(function () {
		                if (this.childNodes.length > 0) {
		                    if (this.childNodes[0].type == "text") {
		                        if (this.childNodes[0].name == "cd") {
		                            cd = this.childNodes[0].value;
		                            if (cd == "") {
		                                jAlert('Please enter subject code', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "code") {
		                            code = this.childNodes[0].value;
		                            if (code == "") {
		                                jAlert('Please enter title', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ddo") {
		                            ddomin = this.childNodes[0].value;
		                            if (ddomin == "") {
		                                jAlert('Please enter day to day observation marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ss") {
		                            ssmin = this.childNodes[0].value;
		                            if (ssmin == "") {
		                                jAlert('Please enter self study marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ut") {
		                            utmin = this.childNodes[0].value;
		                            if (utmin == "") {
		                                jAlert('Please enter unit test marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "proj") {
		                            projmin = this.childNodes[0].value;
		                            if (projmin == "") {
		                                jAlert('Please enter project manimum marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "prac") {
		                            pracmin = this.childNodes[0].value;
		                            if (pracmin == "") {
		                                jAlert('Please enter practical marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "wrt") {
		                            wrtmin = this.childNodes[0].value;
		                            if (wrtmin == "") {
		                                jAlert('Please enter written marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "oral") {
		                            oralmin = this.childNodes[0].value;
		                            if (oralmin == "") {
		                                jAlert('Please enter oral marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        if (code != "" && ddomin != "" && ssmin != "" && utmin != "" && projmin != "" && pracmin != "" && wrtmin != "" && oralmin != "" && oralmax != "") {
		                            var ListDetails = [
							$('#ddlbatch option:selected').val(),
							$('#ddlsemester option:selected').val(),
							code,
							ddomin, //3
							ssmin,
							utmin,
							projmin,
							pracmin, //7
							wrtmin,
							oralmin,
							oralmax,
							$('input[name=radiobutton]:checked').val(),
							$('#ddlclass option:selected').text(),
							cd];
		                            $('#btnsubmit').prop('disabled', 'disabled');
		                            var jsonText = JSON.stringify({ ilist: ListDetails });
		                            $.ajax
							({
							    type: "POST",
							    data: jsonText,
							    url: "PrePrimaryCourseMaster.aspx/InsertupdateCourseDetails",
							    contentType: "application/json; charset=utf-8",
							    dataType: "json",
							    async: false,
							    success: function (msg) {
							        result = msg.d;
							    },
							    error: function (msg) {
							        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
							        });
							        return;
							    }
							});
		                        }
		                    }
		                }
		            });
		        });
		    if (result != "") {
		        if (result != "Error") {
		            if (result != "null" && result != null) {
		                if (result == "-2") {

		                    $('#wait').hide();
		                    jAlert('Course details inserted', 'Information Message', function (r) {
		                        $('#btnsubmit').prop('disabled', null);
		                        $('#txtcode').focus();
		                    });
		                }
		                else {
		                    switch ($('input[name=radiobutton]:checked').val()) {
		                        case "1":

		                            $('#wait').hide();
		                            jAlert('Course details inserted.', 'Information Message', function (r) {
		                            });
		                            break;
		                        case "2":

		                            $('#wait').hide();
		                            jAlert('Course details updated.', 'Information Message', function (r) {
		                            });
		                            break;
		                        default:

		                            $('#wait').hide();
		                            jAlert('Course details  not updated.', 'Information Message', function (r) {
		                            });
		                            break;
		                    }
		                }
		            }
		            else {

		                $('#wait').hide();
		                jAlert('Error occured while inserting course details', 'Error Message', function (r) {
		                });
		                return;
		            }
		        }
		        else {

		            $('#wait').hide();
		            jAlert('Error occured while inserting course details', 'Error Message', function (r) {
		            });
		            return;
		        }
		    }
		    else {

		        $('#wait').hide();
		        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
		        });
		        return;
		    }
		}
		else {
		    if ($('input[name=radiobutton]:checked').val() == "2")
		    //	FunctionDelete();

		        rows.each(function (index) {
		            var cd = "", code = "", ddomin = "", ddomax = "", ssmin = "", ssmax = "", utmin = "", utmax = "", projmin = "", projmax = "", pracmin = "", pracmax = "", wrtmin = "", wrtmax = "", oralmin = "", oralmax = "0";
		            $(this).children("td").each(function () {
		                if (this.childNodes.length > 0) {
		                    if (this.childNodes[0].type == "text") {
		                        if (this.childNodes[0].name == "cd") {
		                            cd = this.childNodes[0].value;
		                            if (cd == "") {

		                                jAlert('Please enter subject code', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "code") {
		                            code = this.childNodes[0].value;
		                            if (code == "") {
		                                jAlert('Please enter title', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ddo") {
		                            ddomin = this.childNodes[0].value;
		                            if (ddomin == "") {
		                                jAlert('Please enter day to day observation marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ss") {
		                            ssmin = this.childNodes[0].value;
		                            if (ssmin == "") {
		                                jAlert('Please enter self study marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "ut") {
		                            utmin = this.childNodes[0].value;
		                            if (utmin == "") {
		                                jAlert('Please enter unit test marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "proj") {
		                            projmin = this.childNodes[0].value;
		                            if (projmin == "") {
		                                jAlert('Please enter project manimum marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "prac") {
		                            pracmin = this.childNodes[0].value;
		                            if (pracmin == "") {
		                                jAlert('Please enter practical marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "wrt") {
		                            wrtmin = this.childNodes[0].value;
		                            if (wrtmin == "") {
		                                jAlert('Please enter written marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        else if (this.childNodes[0].name == "oral") {
		                            oralmin = this.childNodes[0].value;
		                            if (oralmin == "") {
		                                jAlert('Please enter oral marks', 'Information Message', function (r) {
		                                    this.childNodes[0].focus();
		                                });
		                                return;
		                            }
		                        }
		                        if (code != "" && ddomin != "" && ssmin != "" && utmin != "" && projmin != "" && pracmin != "" && wrtmin != "" && oralmin != "" && oralmax != "") {
		                            var ListDetails = [
							$('#ddlbatch option:selected').val(),
							$('#ddlsemester option:selected').val(),
							code,
							ddomin, //3
							ssmin,
							utmin,
							projmin,
							pracmin, //7
							wrtmin,
							oralmin,
							oralmax,
							$('input[name=radiobutton]:checked').val(),
							$('#ddlclass option:selected').text(),
							cd];
		                            $('#btnsubmit').prop('disabled', 'disabled');
		                            var jsonText = JSON.stringify({ ilist: ListDetails });
		                            $.ajax
							({
							    type: "POST",
							    data: jsonText,
							    url: "PrePrimaryCourseMaster.aspx/InsertupdateCourseDetails",
							    contentType: "application/json; charset=utf-8",
							    dataType: "json",
							    async: false,
							    success: function (msg) {
							        result = msg.d;
							    },
							    error: function (msg) {
							        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
							        });
							        return;
							    }
							});
		                        }
		                    }
		                }
		            });
		        });
		    if (result != "") {
		        if (result != "Error") {
		            if (result != "null" && result != null) {
		                if (result == "-2") {

		                    $('#wait').hide();
		                    jAlert('Course details inserted', 'Information Message', function (r) {
		                        $('#btnsubmit').prop('disabled', null);
		                        $('#txtcode').focus();
		                    });
		                }
		                else {
		                    switch ($('input[name=radiobutton]:checked').val()) {
		                        case "1":

		                            $('#wait').hide();
		                            jAlert('Course details inserted.', 'Information Message', function (r) {
		                            });
		                            break;
		                        case "2":

		                            $('#wait').hide();
		                            jAlert('Course details updated.', 'Information Message', function (r) {
		                            });
		                            break;
		                        default:

		                            $('#wait').hide();
		                            jAlert('Course details  not updated.', 'Information Message', function (r) {
		                            });
		                            break;
		                    }
		                }
		            }
		            else {

		                $('#wait').hide();
		                jAlert('Error occured while inserting course details', 'Error Message', function (r) {
		                });
		                return;
		            }
		        }
		        else {

		            $('#wait').hide();
		            jAlert('Error occured while inserting course details', 'Error Message', function (r) {
		            });
		            return;
		        }
		    }
		    else {
		        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
		        });
		        return;
		    } 
		}
	}
	function AssignvalueTextBoxes(item)
	{
		$('#hiddenCode')[0].value = item.ID;
		$('#ddlbatch')[0].value = item.BatchCode;
	}
	function addTableRow(jQtable, count) 
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		count = table.rows.length ;
		jQtable.each(function()
		{
			var $table = $(this);
			var n = $('tr:last td', this).length + 1;
			var tds;
			if (((count) % 2) === 0)
				tds = "<tr class='odd'>";
			else
				tds = "<tr class='even'>";
			for (var i = 0; i < n; i++) {
				switch (i) 
				{
					case 0:
						tds += "<td style='width:5%;'align='center'>";
						tds += createcheckBox(count, "_" + count);
						tds += "</td>";
						break;
					case 1:
					    tds += "<td style='width:5%;'align='left'>";
					    if ((count) < 10)
					        tds += createTextboxwithvalueDisabled(count, "cd", "40px", '0' + (count));
					    else
					        tds += createTextboxwithvalueDisabled(count, "cd", "40px", +(count));
					    tds += "</td>";
					    break;
					case 2:
						tds += "<td style='width:10%;'align='center' >";
						tds += createTextboxwithvalue(count, "code", "250px", '');
						tds += "</td>";
						break;
					case 3:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "ddo", "40px", 2);
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    //tds += "</td>";
					    tds += "</td>";
						break;
					case 4:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "ss", "40px", 2);
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ss' id='txtNumericss_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ss' id='txtNumericss_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    tds += "</td>";
						break;
					case 5:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "ut", "40px", 2);
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ut' id='txtNumericut_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ut' id='txtNumericut_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    tds += "</td>";
						break;
					 case 6:
					     tds += "<td style='width:5%;'align='center' >";
					     //tds += createNumericTextboxes(count, "proj", "40px", 2);
					     if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					         tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					     else
					         tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					     tds += "</td>";
						break;
					case 7:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "prac", "40px", 2);
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    //tds += "</td>";
					    tds += "</td>";
						break;
					case 8:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "wrt", "40px", 2);
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='wrt' id='txtNumericwrt_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='wrt' id='txtNumericwrt_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    //tds += "</td>";
					    tds += "</td>";
						break;
					case 9:
					    tds += "<td style='width:5%;'align='center' >";
					    //tds += createNumericTextboxes(count, "oral", "40px", 2);
					    //tds += "</td>";
					    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oral' id='txtNumericoral_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' />";
					    else
					        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oral' id='txtNumericoral_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
					    //tds += "</td>";
					    tds += "</td>";
					    break;
					case 10:
					    tds += "<td style='width:10%;'align='left' >";
					    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='0' disabled='disabled' readonly/>";
					    tds += "</td>";

					    break;              
				}
			}
			tds += '</tr>';
			if ($('tbody', this).length > 0) 
			{
				$('tbody', this).append(tds);
			}
			else 
			{
				$(this).append(tds);
			}
		});
		$('#CodeTable tr:last input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			keypress(textbox);
		});
	}
	function addTableRowwithvalue(jQtable, msg) {
	    debugger;
		deleteRow('CodeTable', 0);
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length ;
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
			                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
			                    tds += createcheckBox(count, "_" + count,"disabled");
			                else
			                    tds += createcheckBox(count, "_" + count);
			                tds += "</td>";
			                break;
			            case 1:
			                tds += "<td style=' b  :10%;'align='center'>";
			                //							tds += createTextboxwithvalue(count, "cd", "40px", msg.d[z].SubjectCode);
			                //							tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
			                    tds += createTextboxwithvalueDisabled(count, "cd", "40px", msg.d[z].SubjectCode);
			                else
			                    tds += createTextboxwithvalue(count, "cd", "40px", msg.d[z].SubjectCode);
			                tds += "</td>";
			                break;
			            case 2:
			                tds += "<td style='width:10%;'align='center' >";
			                //							tds += createTextboxwithvalue(count, "code", "250px", msg.d[z].Title);
			                //							tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
			                    tds += createTextboxwithvalueDisabled(count, "code", "250px", msg.d[z].Title);
			                else

			                    tds += createTextboxwithvalue(count, "code", "250px", msg.d[z].Title);
			                tds += "</td>";
			                break;
			            case 3:

			                tds += "<td style='width:5%;'align='center' >";
			                //							tds += createNumericTextboxwithvalue(count, "ddo", "40px", 2, msg.d[z].DDOMaxMarks);
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].DDOMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].DDOMaxMarks + "' />";
			                //tds += "</td>";
			                tds += "</td>";
			                break;
			            case 4:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "ss", "40px", 2, msg.d[z].SSMaxMarks);
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ss' id='txtNumericss_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].SSMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ss' id='txtNumericss_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].SSMaxMarks + "' />";
			                tds += "</td>";
			                //tds += "</td>";
			                break;
			            case 5:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "ut", "40px", 2, msg.d[z].UTMaxMarks);
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ut' id='txtNumericut_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].UTMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ut' id='txtNumericut_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].UTMaxMarks + "' />";
			                tds += "</td>";
			                //tds += "</td>";
			                break;
			            case 6:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "proj", "40px", 2, msg.d[z].PROMaxMarks);
			                //tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PROMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PROMaxMarks + "' />";
			                tds += "</td>";
			                break;
			            case 7:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "prac", "40px", 2, msg.d[z].PRACMaxMarks);
			                //tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRACMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRACMaxMarks + "' />";
			                tds += "</td>";
			                break;
			            case 8:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "wrt", "40px", 2, msg.d[z].WRTMaxMarks);
			                //tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='wrt' id='txtNumericwrt_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].WRTMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='wrt' id='txtNumericwrt_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].WRTMaxMarks + "' />";
			                tds += "</td>";
			                break;
			            case 9:
			                tds += "<td style='width:5%;'align='left' >";
			                //tds += createNumericTextboxwithvalue(count, "oral", "40px", 2, msg.d[z].ORALMaxMarks);
			                //tds += "</td>";
			                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oral' id='txtNumericoral_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].ORALMaxMarks + "' />";
			                else
			                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oral' id='txtNumericoral_" + count + "' style='width:40px;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].ORALMaxMarks + "' />";
			                tds += "</td>";
			                break;
			            case 10:
			                tds += "<td style='width:10%;'align='left' >";
			                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].UniformFee + "' disabled='disabled' readonly/>";
			                tds += "</td>";
			                break;
			        }
			    }
			    tds += '</tr>';
			    if ($('tbody', this).length > 0)
			        $('tbody', this).append(tds);
			    else
			        $(this).append(tds);
			});
		}
		$('#CodeTable input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			keypress(textbox);
		});
	}
	function keypress(control) 
	{
		$(control).bind('keydown', function(e) {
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
		return this.each(function() 
		{
			var fields = $(this).parents('form:eq(0),body').find('input');
			var index = fields.index(this);
			if (index > -1 && (index + 1) < fields.length) 
			{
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
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;
			for (var i = 1; i < rowCount; i++) 
			{
				var row = table.rows[i];
				if (isCheck == 1) 
				{
					var chkbox = row.cells[0].childNodes[0];
					if (null != chkbox && true == chkbox.checked) 
					{
						table.deleteRow(i);
						rowCount--;
						i--;
					}
				} 
				else 
				{
					table.deleteRow(i);
					rowCount--;
					i--;
				}
			}
			CheckCellValue(tableID);
		} 
		catch (e) 
		{
			alert(e);
		}
	}
	function CheckCellValue(tableID) 
	{
		var table = document.getElementById(tableID);
		var rowCount = table.rows.length;
		var rowNumber = 0;
		for (var i = 0; i < rowCount; i++) {
			var row = table.rows[i];
			var srno = row.childNodes[1];
			if (null != srno) {
				if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
					srno.innerText = parseInt(rowNumber) + 1;
					rowNumber++;
				}
			}
		}
	}        
	function fnDownloadFile()
	{
		$.ajax
		({
			type: "POST",
			url: "PrePrimaryCourseMaster.aspx/DownloadFile",
			data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'"+$('#ddlclass option:selected').text()+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",                
			success: function(msg) 
			{
				getExcelFile(0);
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) 
				{ 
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
		var content = "<form id='frmFile' method='post' enctype='application/data' action='../reports/DownloadFileHandler.ashx?FileName=secondaryMarksDetails.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
		frameWindow.document.open();
		frameWindow.document.write(content);
		frameWindow.document.close();
	}  
	function GetMenusDetails() 
	{   
		var arr=[];
		$.ajax({
			type: 'POST',
			dataType: 'json',
			contentType: 'application/json',
			data: '{Type: "' + 38 + '"}',
			url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
			success: function(msg)
			{
				if(msg.d.length > 0)
				{
					var id="", pre=0, pri=0, sec=0;
					for(var i=0; i < msg.d.length; i++)
					{
						var ad=[msg.d[i].MenuID];
						arr.push(ad);
						if(parseInt(ad) == "38")
							pre=1;
						if(parseInt(ad) == "39")
							pri = 1 ;
					   if(parseInt(ad) == "40")
							sec = 1 ;
					}
					if(parseInt(msg.d.length) > "1" && parseInt(pre) == "1")
					{
						for(var k = 38;k < 41; k++)
						{
							  var b=true;
							  for (var p= 0; p < arr.length; p++)
							  {
								  if(k==arr[p])
								  {
									   b=false;
									   var id="#g"+k;
									   $(id).show();
								  }
							  }
							  if(b)
							  {
								 var id="#g"+k;
								 $(id).hide();
							  }
						 }
					}
					var data=document.location.pathname.match(/[^\/]+$/)[0];
					
					if(data=="PrePrimaryCourseMaster.aspx" && parseInt(pre) == "1")
						return false;
					else if(data=="PrimaryCourseMaster.aspx" && parseInt(pri) == "1")
						return false;
					else if(data=="CourseMaster.aspx" && parseInt(sec) == "1")
					    return false;
					else if (data == "kindergardencourseMaster.aspx" && parseInt(kin) == "1")
					    return false;
						
					if(parseInt(pre) == "1")
						window.parent.location = "../Master/PrePrimaryCourseMaster.aspx";
					else if(parseInt(pre) != "1" && parseInt(pri) == "1")
						window.parent.location = "../Master/PrimaryCourseMaster.aspx";
					else if(parseInt(pre) != "1" && parseInt(sec) == "1")
					    window.parent.location = "../Master/CourseMaster.aspx";
					else if (parseInt(pre) != "1" && parseInt(kin) == "1")
					    window.parent.location = "../Master/kindergardencourseMaster.aspx";
				}
				else
				{
					for(var k = 38;k < 41; k++)
					{
						var id="#g"+k;
						$(id).show();
					}
				}
			},
			error: function()
			{
				jAlert('Error occured.','Error Message',function(r)
				{
				});
			}
		});
}
function CountTotal(id, count) {

    var Total_A = parseInt($('#txtNumericddo_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericddo_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericddo_' + count).val()) +
            parseInt($('#txtNumericss_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericss_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericss_' + count).val()) +
            parseInt($('#txtNumericut_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericut_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericut_' + count).val()) +
            parseInt($('#txtNumericproj_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericproj_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericproj_' + count).val()) +
            parseInt($('#txtNumericprac_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericprac_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericprac_' + count).val()) +
            parseInt($('#txtNumericwrt_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericwrt_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericwrt_' + count).val()) +
            parseInt($('#txtNumericoral_' + count).val().toUpperCase() == "NA" ? "0" : $('#txtNumericoral_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericoral_' + count).val());




    $('#txtNumerictotA_' + count)[0].value = Total_A;

}


    </script>
    <input type="hidden" id="shiva" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchCode" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" id="hidden1" enableviewstate="true" />
    <input type="hidden" id="hiddenClass" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Exam  >> Pre-Primary  Subject Master For Result </span>
        <div class="header" style="padding-left:35%;">
   <table style="font-size: 16px;">
        <tr id="trpri">
             <%--  <td id="Td1" <%--style="display:none;"
                 <a  href="kindergardencourseMaster.aspx"> <input type="radio"  value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardencourseMaster.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>--%>
             <td id="g38" <%--style="display:none;"--%>>
                 <a  href="PrePrimaryCourseMaster.aspx" > <input type="radio" checked="checked" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g39" <%--style="display:none;"--%>>
                <a  href="PrimaryCourseMaster.aspx"><input type="radio"  value="3" id="rbtcomputer" class="inputRadio" 
                name="menu" onclick="window.open('PrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g40" <%--style="display:none;"--%>>
                <a  href="CourseMaster.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio" 
                name="menu" onclick="window.open('CourseMaster.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>&nbsp;&nbsp;
            </td>
               <td id="g41"style="display: none;">
                    <a href="JuniorCourseMaster.aspx">
                        <input type="radio"  value="5" id="Radio1" class="inputRadio" name="menu"
                            onclick="window.open('JuniorCourseMaster.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>&nbsp;&nbsp;
                </td>
              
          </tr>
    </table>
            </div>
    <div class="header" style="background-color:#D6E5F5;color:#050D14;">
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
        <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Standard&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Semester
                </td>
       <%--         <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                       <option value="3">First Unit Test</option>
                        <option value="1">First Semester</option>
                         <option value="4">Second Unit Test</option>
                        <option value="2">Second Semester</option>
                    </select>
                </td>--%>

                           <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                       <%--<option value="3">Ist Term</option>--%>
                       <option value="3">FIRST TERM</option>
                       <option value="1">SECOND TERM</option>
                        <%--<option value="1">2nd Term</option>--%>
                    <%--     <option value="4">Second Unit Test</option>
                        <option value="2">Second Semester</option>--%>
                    </select>
                </td>
            </tr>                        
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%;">
            <tr>
                <td colspan="8" style="background-color:#D6E5F5;color: Red; font-weight: bolder; font-family: Book Antiqua;" align="Center">
                    SUBJECT CATEGORY</td>
                <%--<td style="background-color:#D6E5F5;color:Navy;" align="right">
                    ALL EXAMS
                </td>
                <td align="left" style="background-color:#D6E5F5;color:Navy;">
                    <input type="checkbox" id="Checkbox11" onclick="funcheckall(this);" />
                </td>
                <td style="background-color:#D6E5F5;color:Navy;" colspan="2">
                </td>--%>
            </tr>
            <tr>
                <td class="sty1" align="right">
                    Day To Day Observation
                    /
                    Uniform -</td>
                <td align="left" class="sty2">
                    <b>DDO </b>
                </td>
                <td align="right" style="width: 145px" class="sty1">
                    Behaviour -</td>
                <td class="sty2">
                   <b>BHR</b>
                </td>
                <td  align="right" class="sty1">
                    Submission -</td>
                <td class="sty2">
                   <b>SBM</b>
                </td>
                <td  align="right" class="sty1">
                    Attendence -</td>
                <td colspan="3" class="sty2">
                    ATD
                </td>
            </tr>
            <tr>
                <td class="sty1" align="right">
                    Practical -</td>
                <td class="sty2">
                    <b>PRAC</b>
                </td>
                <td align="right" style="width: 145px" class="sty1">
                    Written -</td>
                <td class="sty2">
                    <b>WRN </b>
                </td>
                <td align="right" class="sty1">
                    Oral -</td>
                <td class="sty2">
                    <b>ORAL </b>
                </td>
            </tr>
                        <tr>
                <td colspan="4" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <table class="data-table" id="CodeTable" style="width:100%">
            <tr>
                <td class="Label" style="width: 1%;" align="center">
                </td>
                <td class="Label sty2" style="width: 5%;" align="center">
                    Subject code
                </td>
                <td class="Label sty2" style="width: 30%;" align="center">
                    Subject Title
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    DDO
                    <br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    BHR<br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                                        SBM<br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    <b>ATD</b> <br />
                                        (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                                        PRAC<br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    WRN<br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    ORAL<br />
                    (Marks)
                </td>
                <td class="Label sty2" style="width: 10%;" align="center">
                    TOTAL<br />
                    (Marks)
                </td>
            </tr>
        </table>
        <table class="data-table" style="width:100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" tabindex="-1" value="Submit" type="button" onclick="fninsertcourse();" />
                    <input class="button" tabindex="-1" id="btndownload" value="DownLoad File" type="button"
                        disabled="disabled" onclick="fnDownloadFile()" style="display: none;" />
                    <input class="button btn-danger" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                 <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />

                </td>
            </tr>
        </table>
    </div>

          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
