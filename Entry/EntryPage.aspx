<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="EntryPage.aspx.cs" Inherits="Entry_EntryPage" Title="BharatMata High School" %>

<%@ MasterType VirtualPath="~/MasterPage/MasterPage.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
               <link href="../Chart/bootstrap.css" rel="stylesheet" type="text/css">
               </link>
    
    
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
        .input-disabled
        {
            background-color:pink;border:1px solid #ABADB3;padding:2px 1px;
        }
        input:required:invalid, input:focus:invalid {
        background-image: url('../Images/download1.png');
        background-position: right top;
        background-repeat: no-repeat;
       }
       input:required:valid {
        background-image: url('../Images/download2.png');
        background-position: right top;
        background-repeat: no-repeat;
       }
    </style>

    <script type="text/javascript" language="javascript">
    $(document).ready(function() {
        $('#txtbank').hide();
        $('#txtdd').hide();
//        $('#txtapplicant').blur(function () {
//            if (($('#txtapplicant')[0].value) != "" && ($('#txtapplicant')[0].value).toUpperCase() != "NEW") {
//                GetArrearsdata();
//            }
//        });


        $('#txtfathername').blur(function () {
            if (($('#txtfathername')[0].value) != "" && ($('#txtfathername')[0].value).toUpperCase() != "NEW") {
                fnduplicatename();
            }
        });

        $('#txtapplicant').focus();
        $('#ddlbatch').val("0");
        fngetbatchcode($('input[name=Chknewupdate]:checked').val());
//        $('#ddluniformtype').multipleSelect({
//            multiple: true
//        });
//        $('#ddluniformtype').change(function() {
//            console.log($(this).val());
//        }).multipleSelect({
//            width: '100%'
//        });
        $('#chkcanceladmsion').prop('disabled',true);
        $('#ddlbatch').bind('change', function() 
		{
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
				$('#ddlclass').focus();
			}
		});
		$('#ddlclass').blur(function()
		{
		    $('#ddldivision').focus();
		});
//        $('#chkstatus1').on('change', function()
//        { 
//            if (this.checked) 
//            {
//                    if($('input[name=name="Chknewupdate"]:checked').val() == "1")
//                    {
//                        if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
//                            $('#txtbookfees')[0].value= parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
//                        else
//                            $('#txtbookfees')[0].value=$('#hiddenIDcard')[0].value;
//                    }
//                    if($('input[name=name="Chknewupdate"]:checked').val() == "2")
//                    {
//                        if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
//                            $('#txtbookfees')[0].value= parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
//                        else if($('#chkstatus1').prop("checked") == true)
//                        $('#txtbookfees')[0].value=$('#hiddenIDcard')[0].value;
//                    }
//                    
//                    onblurCalculation(this);
//            }
//            else
//            {
//                    if($('#chkstatus2').prop("checked") == true && $('#chkstatus1').prop("checked") == false)
//                    {
//                        jAlert('Please select Sem-I First','Information Message',function(r){
//                        $('#txtbookfees')[0].value=0.00;
//                        });
//                        return;
//                    }
//                    $('#txtbookfees')[0].value=0.00;
//                    onblurCalculation(this);
//            }
//        });
//        $('#chkstatus2').on('change', function()
//        { 
//            if (this.checked) 
//            {
//                if($('input[name=name="Chknewupdate"]:checked').val() == "1")
//                {
//                    if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
//                        $('#txtbookfees')[0].value= parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
//                    else if($('#chkstatus2').prop("checked") == true && $('#chkstatus1').prop("checked") == false)
//                    {
//                        jAlert('Please select Sem-I First','Information Message',function(r){
//                        $('#txtbookfees')[0].value=0.00;
//                        });
//                        return;
//                    }
//                }
//                if($('input[name=name="Chknewupdate"]:checked').val() == "2")
//                {
//                    if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
//                        $('#txtbookfees')[0].value= parseFloat($('#hiddenIDcard1')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
//                    else if($('#chkstatus1').prop("checked") == true)
//                        $('#txtbookfees')[0].value=$('#hiddenIDcard')[0].value;
//                }
//                onblurCalculation(this);
//            }
//            else
//            {
//                if($('#chkstatus1').prop("checked") == true)
//                    $('#txtbookfees')[0].value=$('#hiddenIDcard')[0].value;
//                else
//                    $('#txtbookfees')[0].value=0.00;
//                onblurCalculation(this);
//            }
//        });
        $('#chkstatus').on('change', function() 
        { 
            if (this.checked) 
            {
                    $('#txttermfeeii')[0].value=$('#hiddebterm2')[0].value;
                    if($('input[name=name="Chknewupdate"]:checked').val() == "2")
                    {
                        $('#txttermfeeii')[0].value=termfee2;
                    }
                    onblurCalculation(this);
            }
            else
			{
                    $('#txttermfeeii')[0].value=0.00;
                    onblurCalculation(this);
            }
            });


            $('#chkstatus12').on('change', function () {
                if (this.checked) {
                    $('#txttermfeei')[0].value = $('#hiddebterm1')[0].value;
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {
                        $('#txttermfeei')[0].value = termfee;
                    }
                    onblurCalculation(this);
                }
                else {
                    $('#txttermfeei')[0].value = 0.00;
                    onblurCalculation(this);
                }
            });
		fnImagesave();
		$('#txtchequedate')[0].value = fngetDate(); 
		$('#txtchequedate').datepicker({
			showOn: "button",
			  buttonImage: "../Images/calendar.gif" ,
			  buttonImageOnly: true,
			  buttonText: "Select date",
			 dateFormat: 'dd/mm/yy'
		});
		$("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
		$("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
		$('#txtdate').datepicker({
			dateFormat: 'dd/mm/yy'
		});
		$('#tdremarks').empty();
		var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview");
		fnGetUniformType();
		fnAccessApply(Controlarr);
		$('#txtdate')[0].value = fngetDate();          
		$('#txtapplicant').bind('keyup', function(e) 
		{
			if ($('#txtapplicant')[0].value != "") {
				if ($('#txtapplicant')[0].value.length >= 1) {
				    fngetStudentCode($('#txtapplicant'));

				}
			}
		});
		$('#txtreceiptno').bind('keyup', function(e) 
		{
			if ($('#txtreceiptno')[0].value != "") {
				if ($('#txtreceiptno')[0].value.length > 0) {
					fngetReceiptNo($('#txtreceiptno'));
				}
			}
		});
		$("#txtdate").click(function() 
		{
			return validateDate($("#txtdate")[0].value, "#txtdate");
		});
		$("#txtdate").blur(function() 
		{
			if ($("#txtdate")[0].value != "")
				return validateDate($("#txtdate")[0].value, "#txtdate");
			else
				$("#txtdate").focus();
		});
		$("#txtchequedate").blur(function() {
			return validateDate($("#txtchequedate")[0].value, "#txtchequedate");
		});
		$("#txtduedate").blur(function() {
			return validateDate($("#txtduedate")[0].value, "#txtduedate");
		});
		
		$('#ddlbatch').blur(function() 
		{
			onblurCalculation(0);
			$('#ddlclass').focus();
		});
		$('#txtapplicant').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) {
				e.preventDefault();
				if ($('#txtapplicant')[0].value == "") {
					jAlert('Please enter applicant', 'Information Message', function(r) {
						$('#txtapplicant').focus();
					});
					return;
				}
				else {
					
				}
			}
		});
		$('#ddlclass').bind("change", function() 
		{
			if ($(this).val() != "0") {
				fnGetBookType();
				fnGetDivision();
				fngetClassDetails();
				$('#ddldivision').focus();
			}
		});
		$('#txtchequeno').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) 
			{
				e.preventDefault();
				if ($('#txtchequeno')[0].value != "6") 
				{   
					checkLength($('#txtchequeno'));
				}
			}
		}); 
		$('#txtchequeno').blur(function()
		{
		    if($('#txtchequeno')[0].value !="" && $('#txtchequeno')[0].value !="0" && $('#txtchequeno')[0].value.length >="4")
		    {
		        $('#txtbankname').focus();
		    }
		});
		$('#txtbankname').blur(function()
		{
		    if($('#txtbankname')[0].value == "" && $('#txtchequeno')[0].value !="" && $('#txtchequeno')[0].value !="0")
		    {
		        jAlert('Please enter bank name','Information Message',function(r)
	            {
	                $('#txtbankname').focus();
	            });
		    }
		});
		$('#txtbranch').blur(function()
		{
		    if($('#txtbankname')[0].value != "" && $('#txtchequeno')[0].value !="" && $('#txtchequeno')[0].value !="0")
		    {
		        if($('#txtbranch')[0].value == "")
		        {
		            jAlert('Please enter branch','Information Message',function(r)
	                {
	                    $('#txtbranch').focus();
	                });
	            }
		    }
		});
		$('#txtreceiptno').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) {
				e.preventDefault();
				if ($('#txtreceiptno')[0].value == "") {
					jAlert('Please enter receipt no', 'Information Message', function(r) {
						$('#txtreceiptno').focus();
					});
					return;
				}
				else {
					fnGetExistingReceiptDetails();
				}
			}
}); 
          
		$('#txtbookset').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) {
				e.preventDefault();
				if ($('#txtbookset')[0].value != "")
					$('#txtfeepaid').focus();
			}
		});
		$('#txtbookset').blur(function() {
			if ($('#txtbookset')[0].value != "")
				$('#txtfeepaid').focus();
		});

		$('#ddldivision').blur(function() {
			if ($('#ddldivision')[0].value != "" && $('#ddldivision').val() != "0")
				if ($('#ddlbatch option:selected').val() != "0")
				if ($('#ddlclass option:selected').val() != "0")
				GetRollNumber($('#txtnetpayable')[0]);
//				$('#txtformnumber').focus();
                GetFormNumber();
		});
           
         $('#txtapplicant').focus();
            $("#txtapplicant").live("keydown", function (e) {
                if (e.which == 9)
                    $('#txtapplicant').prop('readonly', true);
                    $('#txtapplicant').css('background-color', 'pink');
            });

            $('#txtapplicant').live("keydown", function (e) {
                if (e.keyCode == 13) {
                    //alert("Enter pressed");
                    $('#txtapplicant').prop('readonly', true);
                    $('#txtapplicant').css('background-color', 'pink');
                    // return false; // prevent the button click from happening
                }
            });
            $('#txtsurname').click(function (e) {

                $('#txtapplicant').prop('readonly', true);
                $('#txtapplicant').css('background-color', 'pink');
            });
            $('#txtname').click(function (e) {

                $('#txtapplicant').prop('readonly', true);
                $('#txtapplicant').css('background-color', 'pink');
            });
            $('#txtapplicant').click(function (e) {

                $('#txtapplicant').prop('readonly', true);
                $('#txtapplicant').css('background-color', 'pink');
            });
            //            $("#txtapplicant").live("keydown", function (e) {
            //                if (e.which == 9)
            //                    if ($('#txtapplicant')[0] != 'NEW') {
            //                        alert("");
            //                    }
            //                $('#txtapplicant').prop('disabled', true);
            //            });



       
});




	var discountamount=0;
	function OnblurApplicant(fld) 
	{
		fld.className = 'normalfld';
		if (LTrim(RTrim(('#txtapplicant')[0].value)) != "")
			fnenternewkeyword()
		else
			$('#txtapplicant').focus();
	}
	function fnGetBookType(selectval)
	{
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetBookTypeWithClass",
			data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					$('#ddlbooktype').get(0).options.length = 0
					$('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
					$.each(msg.d, function(index, item) {
						$('#ddlbooktype').get(0).options[$('#ddlbooktype').get(0).options.length] = new Option(item.BookType, item.ID);
					});
					$('#ddlbooktype').bind("change", function() 
					{
						if ($(this).val() != "0") {
							fnGetbookfees();
						}
					});
					$('#ddlbooktype').val(selectval);
					$('#ddlbooktype').focus();
				}
			},
			error: function(msg) {
				jAlert('Loading Error in book type', 'Error Message', function(r) {
					$('#ddlbooktype').focus();
				});
				return;
			}
		});
	}
	function fnGetDivision(selectval) 
	{
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetDivision",
			data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected')[0].text + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					$('#ddldivision').get(0).options.length = 0
					$('#ddldivision').get(0).options[0] = new Option("Select", "0");
					$.each(msg.d, function(index, item) {
						$('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
					});
					$('#ddldivision').val(selectval);
					$('#ddldivision').focus();
				}
			},
			error: function(msg) {
				jAlert('Loading Error in book type', 'Error Message', function(r) {
					$('#ddldivision').focus();
				});
				return;
			}
		});
	}
	function fnenternewkeyword()
	{
		if (RTrim(LTrim($('#txtapplicant')[0].value.toLowerCase())) == "new") 
		{
			$('#txtsurname').prop("disabled", null);
			$('#txtfathername').prop("disabled", null);
			$('#txtname').prop("disabled", null);
			$('#txtsurname').addClass('inputText');
			$('#txtfathername').addClass('inputText');
			$('#txtname').addClass('inputText');
			$('#txtsurname').css("background-color", "#FFFFFF");
			$('#txtfathername').css("background-color", "#FFFFFF");
			$('#txtname').css("background-color", "#FFFFFF");
			$('#txtsurname').focus();
		}
		else 
		{
			if ($('#txtapplicant')[0].value.length > 5)
				fngetdataOnStudentCodeEnter();
			else
				$('#ddlbatch').focus();
		}
	}
	function fngetdataOnStudentCodeEnter() 
	{
		$.ajax
		({
			type: "POST",
			data: "{student:'" + $('#txtapplicant')[0].value + "'}",
			url: "EntryPage.aspx/GetdetailsOnStudentEnter",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$('#txtapplicant').autocomplete
				({
					source: msg.d,
					selectFirst: true,
					select: function(event, ui) {
					$('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
					$('#txtsurname')[0].value = LTrim(RTrim(loc_array[3]));
					$('#txtname')[0].value = ltrim(RTrim(loc_array[1]));
					$('#txtfathername')[0].value = LTrim(RTrim(loc_array[2]));
					$('#ddlbatch').focus();
						return false;
					}
				});
			},
			error: function(msg) {
			}
		});
	}
	function GetRollNumber(control) {
		$.ajax
		({
			type: "POST",
			data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
			url: "EntryPage.aspx/GetRollNumber",
			contentType: "application/json;charset=utf-8",
			success: function(msg) 
			{
				$('#txtrollnumber')[0].value = msg.d;
			},
			error: function(msg) {
			}
		});
	}
//	function fnImagesave() 
//	{
//		var button = $('#img1'), interval;
//		$.ajax_upload(button, 
//		{
//			action: 'FileHandler.ashx',
//			name: 'myfile',
//			onSubmit: function(file, ext) 
//			{
//			},
//			onComplete: function(file, response) 
//			{
//				button.removeClass('hover');
//				window.clearInterval(interval);
//				$('#img1').show();
//				$('#img1')[0].src = "../Images/Student/" + file;
//				$('#HiddenPhoto')[0].value = "../Images/Student/" + file;
//			} 
//		});
	//	}

	function fnImagesave() {
	    debugger;
	    var button = $('#img1'), interval;
	    $.ajax_upload(button,
		{
		    action: '../Master/FileUploadHandler.ashx',
		    name: 'myfile',
		    onSubmit: function (file, ext) {
		    },
		    onComplete: function (file, response) {
		        debugger;
		        button.removeClass('hover');
		        window.clearInterval(interval);
		        $('#img1').show();
		        debugger;
		        $('#img1')[0].src = "../Images/Student/" + response.split('>')[1].split('<')[0];
		        debugger;
		        $('#HiddenPhoto')[0].value = "../Images/Student/" + response.split('>')[1].split('<')[0];
		    }
		});
	}
	function validateDate(FromDate, FieldName) 
	{
		if (FromDate != "") {
			var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
			if (filter.test(FromDate)) {
			}
			else {
				jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
					$(FieldName)[0].value = "";
					$(FieldName).focus();
				});
			}
		}
	}
	function fngetStudentCode(control) 
	{
	    $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:0,surname:'" + $(control)[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[4]));
				        $('#txtapplicant').attr('readonly', true);
				        $('#txtapplicant').css('background-color', 'pink');
				        $('#txtsurname')[0].value = LTrim(RTrim(loc_array[0]));
				        $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
				        $('#txtfathername')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#ddlbatch').focus();
				        GetArrearsdata(LTrim(RTrim(loc_array[4])));
				        getImagePath(LTrim(RTrim(loc_array[4])));
				        return false;
				    }
				});
		    },
		    error: function (msg) {
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
	}
	function fngetReceiptNo(control) 
	{
		$.ajax
		({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
			data: "{isCondition:14,surname:'" + $(control)[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d > 0) 
				{
					$(control).autocomplete
					({
						source: msg.d,
						select: function(event, ui) {
							var loc_array = ui.item.value.split('|');
							$(control)[0].value = LTrim(RTrim(loc_array[0]));
							return false;
						}
					});
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
			}
		});
	}
	function fnGetExistingDetails() 
	{
		
	}
	function AssignvalueTextBoxes(item) 
	{
		$('#ddlbatch')[0].value = item.BatchCode;
		$('#tdbatchfor')[0].textContent = item.BatchFor;
		$('#txtrollnumber')[0].value = item.RollNumber;
		$('#txtadmissionfee')[0].value = item.AdmissionFee;
		$('#txtformfee')[0].value = item.PaidFeeNEW;
		//$('#txtmonthfee')[0].value = item.monthfee;
		$('#hiddenmonthfee')[0].value = item.monthfee;
		$('#hiddenitlabfee')[0].value = item.ComputerFee;
		$('#ddlcomputermonth')[0].value=item.num;
		$('#txtmaterial')[0].value = item.calenderfee;
		$('#txtidcardfee')[0].value = item.IDCardFee;
		$('#txtotherFee')[0].value = item.OtherFee;
		$('#txtdevelopment')[0].value=item.GrandBalance;
//		$('#txtbookfees')[0].value =item.GrandBook;
		$('#txtsports')[0].value =item.GrandOther;
		$('#txtactivities')[0].value =item.GrandCalender;
		$('#txtuniformnoofset')[0].value = "1";
		$('#hiddenIDcard')[0].value=item.GrandBook;
		$('#hiddenIDcard1')[0].value=item.GrandBook;
		$('#Hiddentotal')[0].value=item.Charitablefee;
		$('#txtcharitablefee')[0].value = item.Charitablefee;
		if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
			$('#txtbookfees')[0].value = parseFloat(item.GrandBook) * 2;
		else
			$('#txtbookfees')[0].value = "0.00";
		//		$('#txttermfeei')[0].value = item.TermFee;
		$('#hiddebterm1')[0].value = item.TermFee;
		$('#hiddebterm2')[0].value=item.TermFee2;
		if($('#chkstatus').checked=="1")
			$('#txttermfeeii')[0].value = item.TermFee2+".00";
		else
			$('#txttermfeeii')[0].value = "0.00";
//		$('#txtitfee')[0].value = item.ComputerFee;

		$('#txttotalfee')[0].innerHTML = item.TotalFee;
		if($('#Hiddenbatchtotal')[0].value == "")
			$('#Hiddenbatchtotal')[0].value = "0";
		else
			$('#Hiddenbatchtotal')[0].value = item.TotalFee;
		onblurCalculation($('#txttotalfee')[0].innerHTML);
		romankey=item.Remark1;
		if((romankey).toUpperCase() == "NR" || (romankey).toUpperCase() == "I" || (romankey).toUpperCase() == "V" || ($('#txtapplicant')[0].value).toUpperCase() == "NEW")
			$('#txtformnumber').attr('disabled',null);
		else
			$('#txtformnumber').attr('disabled',true);
		if (parseFloat($('#txtmonthfee')[0].value) == "0.00" || parseFloat($('#txtmonthfee')[0].value) == "0" || parseFloat($('#hiddenmonthfee')[0].value) == "0" || parseFloat($('#hiddenmonthfee')[0].value) == "0.00")
			$('#txtnoofmonth')[0].value = "0";
		$('#ddlclass').focus();
	}
	var romankey="";    
	function fnGetExistingReceiptDetails() 
	{
		var loc_array = $('#txtreceiptno')[0].value.split('|');
		$('#txtreceiptno')[0].value = loc_array[0];
		$.ajax({
			type: "POST",
			url: "EntryPage.aspx/GetExistingadmissionFormDetails",
			data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) {
					$('#hiddenBatchID')[0].value = msg.d[0].ID;
					AssignvalueTextBoxesReceiptDetails(msg.d[0]);
				}
				else {
					jAlert('Record not found', 'Information Message', function(r) {
						$('#txtreceiptno').focus();
						OnRadioClick($('#rbtexisting'));
					});
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#txtreceiptno').focus();
				});
				return;
			}
		});
	}
	var termfee2=0,idcardfee=0;
	function AssignvalueTextBoxesReceiptDetails(item) 
	{
		$('#txtreceiptno').attr("disabled", "disabled");
		$('#txtsurname').prop("disabled", null);
		$('#txtfathername').prop("disabled", null);
		$('#txtname').prop("disabled", null);
		$('#txtdate')[0].value = item.CreatedDate;
		$('#ddlbatch')[0].value = item.BatchCode;
		$('#ddlbatch').attr("disabled", "disabled");
		$('#tdbatchfor')[0].textContent = item.BatchFor;
		$('#Hiddenbatchtotal')[0].value = item.TotalFee; 
	   if(item.Source!="")
	   {
		   var id=item.Source;
		   var Sem=id.split(',');
		   for(var i=0;i<Sem.length;i++)
		   {
				if(Sem[i]=="1")
					$('#chkstatus1').prop('checked',true);
				else if(Sem[i]=="2")
					$('#chkstatus2').prop('checked',true);
		   }        
	   }
		$('#txtrollnumber')[0].value = item.RollNumber;
		$('#txtrollnumber').prop("disabled", "disabled");
		$('#txtadmissionfee')[0].value = item.AdmissionFee;
		$('#txtformfee')[0].value = item.PaidFeeNEW;
		$('#txtmaterial')[0].value = item.CalenderFee;
		$('#hiddenIDcard')[0].value=item.Grandbookfees;
		$('#hiddenIDcard1')[0].value=item.Grandbookfees;
		termfee2=item.TermFee1;
		if(item.Charitablefee == "")
		{
		    $('#Hiddentotal')[0].value = "0";
		    $('#txtcharitablefee')[0].value = "0";
		}
		else
		{
		    $('#Hiddentotal')[0].value=item.Charitablefee;
		    $('#txtcharitablefee')[0].value = item.Charitablefee;
		}
		if(parseFloat(item.GrandBook) !="0.00" && parseFloat(item.GrandBook) != "0")
		{
			$('#txtbookfees')[0].value = item.GrandBook;
		}
		else
		{
			$('#chkstatus1').prop('checked',false);
			$('#txtbookfees')[0].value = "0.00";
			$('#chkstatus2').prop('checked',false);
			$('#txtbookfees')[0].value = "0.00";
		}
		$('#txttermfeei')[0].value = item.TermFee;
		$('#ddlclass').children('option').remove();
		$("#ddlclass").append("<option value='" + item.BatchFor + "'>" + (item.BatchFor) + "</option>");
		$("#ddlclass").attr("disabled", "disabled");
		$('#txtlabmonth')[0].value=item.GrandComputer;
		$('#ddldivision').children('option').remove();
		$("#ddldivision").append('<option value="' + item.Division + '">' + item.Division + '</option>');
		$("#ddldivision")[0].value = item.Division;
		$('#hiddebterm2')[0].value = item.TermFee2;
		$('#hiddebterm1')[0].value = item.TermFee;
		if(parseFloat(item.TermFee2) !="0.00" && parseFloat(item.TermFee2) != "0")
		{
			$('#chkstatus').prop('checked',true);
			$('#txttermfeeii')[0].value = parseFloat(item.TermFee2);
		}
		else
		{
			$('#chkstatus').prop('checked',false);
			$('#txttermfeeii')[0].value = "0.00";
		}
		$('#txtitfee')[0].value = item.ComputerFee;
		$('#hiddenmonthfee')[0].value = item.monthfee;
		$('#txtmonthfee')[0].value = item.monthfee;
		$('#ddlcomputermonth')[0].value=item.num;
		$('#txtotherFee')[0].value = item.OtherFee;
		$('#txtdevelopment')[0].value=item.GrandBalance;
		 $('#txtbookfees')[0].value = item.GrandBook;
		$('#txtsports')[0].value = item.GrandOther;
		$('#txtactivities')[0].value = item.GrandCalender;
		$('#txtmaterial')[0].value = item.calenderfee;
		$('#txtnoofmonth')[0].value = item.NO;
		$('#txttotalfee')[0].innerHTML = item.TotalFee;
		$('#txtapplicant')[0].value = item.Applicant;
		$('#txtapplicant').attr("disabled", "disabled");
		$('#txtsurname')[0].value = item.SurName;
		$('#txtname')[0].value = item.Name;
		$('#txtfathername')[0].value = item.FatherName;
		$('#hiddenBatchID')[0].value = item.ID;
		$('#txtgrnumber')[0].value = item.GRNumber;
		$('#txtformnumber')[0].value = item.FormNumber;
		$('#txtformnumber').attr("disabled", "disabled");
		$('#txttrustdiscount')[0].value = item.DiscountFee;
		$('#txtnote')[0].value = item.Note;
		discountamount=item.DiscountFee;
		$('#txtnetpayable')[0].value = item.NetFee + parseFloat($('#Hiddentotal')[0].value);
		$('#txtfeepaid')[0].value = item.PaidFee + parseFloat($('#Hiddentotal')[0].value);
		if ($('#txttrustdiscount')[0].value == "")
			$('#txttrustdiscount')[0].value = 0;
		if(item.RollNumber1 == 1)
			$('#radioamount').prop('checked',true);
		else if(item.RollNumber1 == 2)
			$('#radiopercent').prop('checked',true);
		if(parseFloat(item.TotalFee) < parseFloat($('#txtfeepaid')[0].value))
		{
		    if(parseFloat(item.RefundFee) > "0")
		        $('#txtrefund')[0].value = item.RefundFee;
//		    else
//		        $('#txtrefund')[0].value= 0;
		}
		else
		{
		    $('#txtrefund')[0].value = "0.00";
            RadioMenu();
		    if(parseFloat($('#txttrustdiscount')[0].value) > 0)
			    $('#txtbalance')[0].value = (parseFloat($('#txtnetpayable')[0].value)  - parseFloat(discountamount) - parseFloat($('#txtfeepaid')[0].value));
		    else
			    $('#txtbalance')[0].value = (parseFloat($('#txtnetpayable')[0].value)  - parseFloat($('#txtfeepaid')[0].value));
		}
		$('#hiddenAmount')[0].value = item.PaidFee;
		$('#hiddenDate')[0].value = item.Date;
		$('#txtchequeno')[0].value = item.ChequeNo;
		$('#txtchequedate')[0].value = item.ChequeDate;

		$('#ddldivision').attr("disabled", "disabled");
		$('#txtbankname')[0].value = item.BankName;
		$('#txtbranch')[0].value = item.BranchName;
		if (item.Imagepath != null && item.Imagepath != "null" && item.Imagepath != "NULL" && item.Imagepath != "")
			$('#img1')[0].src = item.Imagepath;
		$('#HiddenPhoto')[0].value = item.Imagepath;
		$('#txtbookset')[0].value = item.BookSet;
		$('#txtidcardfee')[0].value=item.IDCardFee;
		$('#txtbookfee')[0].value = item.BookFee;
		$('#txtuniformfee')[0].value = item.UniformFee;
		$('#txtuniformnoofset')[0].value = item.UniformSet;
		$('#Hiddennoofset')[0].value=item.UniformSet;
		fnGetBookType(item.BookType);
		if (item.Isselected)
		{
			$('#chkdiscount').attr('checked', 'checked');
			$('#chkstatus').prop('disabled',true);
			$('#chkstatus1').prop('disabled',true);
			$('#chkstatus2').prop('disabled',true);
			$('#txttrustdiscount').attr('disabled', 'disabled');
		}
		else
		{
			$('#chkdiscount').prop('checked', null);
		}
		fnGetUniformType(item.UniformType);
		fnGetSize(item.size, item.UniformType);
		var vall = item.size;
		$('#chkcanceladmsion').prop('disabled',true);
	}
	function DoCalculationOnBlur(control) 
	{
		$('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
	   var totalfee  = parseFloat($('#txtadmissionfee')[0].value) + parseFloat($('#txtformfee')[0].value) + parseFloat($('#txtidcardfee')[0].value) + parseFloat($('#txtmaterial')[0].value) +
								   parseFloat($('#txtotherFee')[0].value) + parseFloat($('#txttermfeei')[0].value) + parseFloat($('#txttermfeeii')[0].value) +
								   parseFloat($('#hiddenmonthfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value) + parseFloat($('#hiddenitlabfee')[0].value) * parseFloat($('#txtlabmonth')[0].value) + 
//                                       parseFloat($('#txttuitionfee  ')[0].value) + 
								   parseFloat($('#txtuniformfee')[0].value) + parseFloat($('#txtbookfee')[0].value) +
								   parseFloat($('#txtbookfees')[0].value) + parseFloat($('#txtsports')[0].value) + parseFloat($('#txtactivities')[0].value) 
								   + parseFloat($('#txtdevelopment')[0].value); 
	}
	function OnRadioClick(ratio) 
	{
		$('#table1 input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			if (textbox.alt == "")
				textbox.value = "";
			else
				textbox.value = "0.00";
		});
		$('#tdremarks').empty();
		$('#txttrustdiscount').attr("disabled", null);
		$('#txtnoofmonth')[0].value = "1";
		$('#ddluniformtype').attr("disabled", null);
		$('#ddluniformsize').attr("disabled", null);
		$('#txtnote')[0].value = " ";
		$('#chkstatus1').prop('checked',true);
		$('#radioamount').prop('disabled',false);
		$('#radiopercent').prop('disabled',false);
		$('#chkstatus2').prop('checked',true);
		$('#chkstatus').prop('checked',false);
		$('#ddlbatch').val("0");
		$('#txtarrears')[0].value = "0.00";
		$('#ddlbooktype').attr("disabled", null);
		$('#txtreceiptno').attr("disabled", null);
		
		$('#txtformnumber').attr('disabled',null);
		fngetbatchcode($('input[name=Chknewupdate]:checked').val());
		$('#txtapplicant').prop("disabled", null);
		$('#chkstatus').prop('disabled',null);
		$('#chkstatus1').prop('disabled',null);
		$('#chkstatus2').prop('disabled',null);
		$('#txttrustdiscount').prop('disabled',null);
		$('#ddluniformtype').val("0");
		$('#size').val("0");
		$('#ddlcomputermonth').val("0");
		$('#ddlbooktype').val("0");
		$('#txtbookset')[0].value = "1";
		$('#txtuniformnoofset')[0].value = "1";
		$('#img1')[0].src = "../Images/boy_100x100.jpg"
		$('#tdbatchfor')[0].innerText = "";
		$('#txttotalfee')[0].innerText = "0.00";
		$('#txttotalfee')[0].innerHTML = "0.00";
		$('#txttrustdiscount')[0].value="0.00";
		$('#ddldivision').val("0");
		var Access = '<%= Session["Access"] %>';
		if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
			$('#btnsubmit').prop('disabled', null);
		$('#btnview').attr('disabled', 'disabled');
		$('#HiddenPhoto')[0].value = "";
		$('#txtdate')[0].value = fngetDate();
		$('#txtnoofmonth')[0].value = "1";
		$('#txtlabmonth')[0].value="1";
		$('#btnstudent').hide();
		$('#ddlclass').get(0).options.length = 0
		$('#ddlclass').get(0).options[0] = new Option("Select", "0");
		$('#ddldivision').get(0).options.length = 0
		$('#ddldivision').get(0).options[0] = new Option("Select", "0");
		$('#txtreceiptno')[0].value = '000';
		$('#chkdiscount').prop('checked', null);
		$('#txtfeepaid')[0].value = "0";
		$('#txtbalance')[0].value = "0.00";
		$('#txtnetpayable')[0].value = "0.00";
		$('#txtadmissionfee')[0].value = "0.00";
		$('#txtformfee')[0].value = "0.00";
		$('#txtmaterial')[0].value = "0.00";
		$('#txttermfeei')[0].value = "0.00";
		$('#hiddenitlabfee')[0].value = "0.00";
		$('#txtidcardfee')[0].value = "0.00";
		$('#txttermfeeii')[0].value = "0.00";
		$('#txtotherFee')[0].value = "0.00";
		$('#txtbookfees')[0].value = "0.00";
		$('#txtdevelopment')[0].value="0.00";
		$('#txtsports')[0].value = "0.00";
		$('#txtactivities')[0].value = "0.00";
		$('#hiddenmonthfee')[0].value = "0.00";
		$('#txtnoofmonth')[0].value = 1;
		$('#txtuniformfee')[0].value = "0.00";
		$('#txtbookfee')[0].value = "0.00";
		$('#chkcanceladmsion').prop('checked', null);
		if (ratio.value == "2") 
		{
			$('#txtreceiptno').prop('readonly', null);
			$('#rbtexisting').attr('checked', 'checked');
			$('#rbtnew').prop('checked', null);
			$('#txtrollnumber').prop('readonly', null);
			$('#btnDelete').prop('disabled', null);
			$('#btnsubmit')[0].value = "Update";
			$('#txtreceiptno').focus();
			$('#txtarrears')[0].value = "0.00";
			$('#txtnote')[0].value =" ";
			$('#chkcanceladmsion').prop('disabled', null);
		}
		else 
		{
			$('#btnDelete').attr('disabled', 'disabled');
			$('#chkcanceladmsion').attr('disabled', 'disabled');
			$('#btnsubmit')[0].value = "Submit";
			$('#txtreceiptno').attr('readonly', 'readonly');
			$('#txtrollnumber').attr('readonly', 'readonly');
			fngetbatchcode($('input[name=Chknewupdate]:checked').val());
			$('#rbtnew').attr('checked', 'checked');
			$('#rbtexisting').prop('checked', null);
			$('#txtnote')[0].value = "";
			$('#txtdate')[0].value = fngetDate();
			$('#txtapplicant').focus();
		}
		$('#txtrollnumber').prop("disabled", "disabled");
		$('#txtsurname').css("background-color", "#FFFFCC");
		$('#ddlbatch').val("0");
		$('#txtfathername').css("background-color", "#FFFFCC");
		$('#txtname').css("background-color", "#FFFFCC");
//		$('#txtsurname').attr("disabled", "disabled");
//		$('#txtfathername').attr("disabled", "disabled");
//		$('#txtname').attr("disabled", "disabled");
}


function GetArrearsdata(applicant) {
    debugger;
    $.ajax
		({
		    type: "POST",
		    data: "{student:'" + applicant + "'}",
		    url: "EntryPage.aspx/GetStudentArrearsdata",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "" && msg.d != "null") {
		            $('#txtarrears')[0].value = msg.d[0].Arrears;
		        }
		        else {
		            $('#txtarrears')[0].value = "0.00";
		        }
		    },
		    error: function (msg) {
		    }
		});
}



	var extraamount = 0;
	
	function onBlurvalidation(obj) 
	{
		obj.className = 'normalfld';
		if (obj.value == "") {
			if (obj.id == "txtreceiptno") {
				jAlert('Please enter receipt no.', 'Information Message', function(r) {
					$('#txtreceiptno').focus();
				});
				return
			}
			if (obj.id == "txtrollnumber") {
				jAlert('Please enter roll no.', 'Information Message', function(r) {
					$('#txtrollnumber').focus();
				});
				return
			}
//			if (obj.id == "txtformnumber") {
//				jAlert('Please enter form no.', 'Information Message', function(r) {
//					$('#txtformnumber').focus();
//				});
//				return
//			}
			if (obj.id == "txtfeepaid") {
				jAlert('Please enter paid fee.', 'Information Message', function(r) {
					$('#txtfeepaid').focus();
				});
				return
			}
		}
		else 
		{
			if (obj.id == "txtformnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
				$.ajax
				({
					type: "POST",
					url: "EntryPage.aspx/CheckDuplicateFormNumber",
					data: "{FormNumber:'" + obj.value + "'}",
					contentType: "application/json;charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg != null) 
						{
							if (msg.d != null) 
							{
//								switch (msg.d) 
//								{
//									case "true":
//										jAlert('Form number already exists.', 'Information Message', function(r) {
//											$('#txtformnumber').focus();
//										});
//										return
//										break;
//									default:
//										break;
//								}
							}
						}
					},
					error: function(msg) {
					}
				});
			}
			else if (obj.id == "txtformnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 2) 
			{
				$.ajax
				({
					type: "POST",
					url: "EntryPage.aspx/CheckDuplicateFormNumberOnUpdation",
					data: "{FormNumber:'" + obj.value + "',Applicant:'" + $('#txtapplicant')[0].value + "'}",
					contentType: "application/json;charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg != null) {
							if (msg.d != null) {
								switch (msg.d) {
									case "true":
										jAlert('Form number already exists.', 'Information Message', function(r) {
											$('#txtformnumber').focus();
										});
										return
										break;
									default:
										break;
								}
							}
						}
					},
					error: function(msg) {
					}
				});
			}
			if (obj.id == "txtrollnumber" && $('input[name=name="Chknewupdate"]:checked').val() == 1) 
			{
				$.ajax
				({
					type: "POST",
					url: "EntryPage.aspx/CheckDuplicateRollNumber",
					data: "{RollNumber:'" + obj.value + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',classid:'" + $('#ddlclass option:selected').text() + "'}",
					contentType: "application/json;charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg != null) {
							if (msg.d != null) 
							{
//								switch (msg.d) 
//								{
//									case "true":
//										jAlert('Roll number already exists.', 'Information Message', function(r) {
//											$('#txtrollnumber').focus();
//										});
//										return
//										break;
//									default:
//										break;
//								}
							}
						}
					},
					error: function(msg) {
					}
				});
			}
		} //if blank
	}
	function GetFormNumber() {
		$.ajax
		({
			type: "POST",
			data: "{student:'" + $('#txtapplicant')[0].value + "'}",
			url: "EntryPage.aspx/GetFormNo",
			contentType: "application/json;charset=utf-8",
			success: function(msg) 
			{
				$('#txtformnumber')[0].value = msg.d;
				$('#txtformnumber').prop('disabled', true);
			},
			error: function(msg) {
			}
		});
	}
//	function GetFormNumber()
//	{
//	    $.ajax({
//	        type: "POST",
//	        rrl: "EntryPage.aspx/GetFormNo",
//	        data: "{student:'" + $('#txtapplicant')[0].value + "'}",
//	        contentType: "application/json;charset=utf-8",
//	        success: function(msg)
//	        {
//	            if(msg.d != null && msg.d != "")
//	            {
//	                $('#txtformnumber')[0].value= msg.d;
//	            }
//	        },
//	        error: function(msg)
//	        {
//	        
//	        }
//	    });
//	}
	function StudentCodeValidation(obj) 
	{
		obj.className = 'normalfld';
		if (obj.value != "") 
		{
			if (obj.id == "txtapplicant" && $('input[name=name="Chknewupdate"]:checked').val() == 1) {
				$.ajax
				({
					type: "POST",
					url: "EntryPage.aspx/CheckDuplicateStudentCode",
					data: "{StudentCode:'" + obj.value + "'}",
					contentType: "application/json;charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg != null) {
							if (msg.d != null) {
								switch (msg.d) {
									case "true":
										jAlert('Student Code already exists Contact to admin.', 'Information Message', function(r) {
											 OnRadioClick(2);
											 $('#txtapplicant').focus();
										});
										return
										break;
									default:
										break;
								}
							}
						}
					},
					error: function(msg) {
					}
				});
			}
		}
	}
	function fninsertFormadmission() 
	{
		var Trustdiscount=0,duration=0, amountad=0, Exam=0;
		if ($("#txtdate")[0].value == "") {
			jAlert('Please enter admission date', 'Information Message', function(r) {
				$('#txtdate').focus();
			});
			return;
		}
		if ($('#txtapplicant')[0].value == "") {
			jAlert('Please enter student code', 'Information Message', function(r) {
				StudentCodeValidation($('#txtapplicant'));
				$('#txtapplicant').focus();
			});
			return;
		}
		if ($('#txtname')[0].value == "") 
		{
			jAlert('Please Enter first name.', 'Information Message', function(r) {
				$('#txtname').focus();
			});
			return;
		}
//		if ($('#txtfathername')[0].value == "") 
//		{
//			jAlert('Please Enter father name.', 'Information Message', function(r) {
//				$('#txtfathername').focus();
//			});
//			return;
//		}
		if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
			jAlert('Please select standard.', 'Information Message', function(r) {
				$('#ddlclass').focus();
			});
			return;
		}
		if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
			jAlert('Please select division.', 'Information Message', function(r) {
				$('#ddldivision').focus();
			});
			return;
		}
		if ($('#txtfeepaid')[0].value == "") {
			jAlert('Please enter paid fee.', 'Information Message', function(r) {
				$('#txtfeepaid').focus();
			});
			return;
		}
		onBlurvalidation($('#txtformnumber'));
//		if ($('#txtformnumber')[0].value == "") {
//			jAlert('Please enter form number', 'Information Message', function(r) {

//				$('#txtformnumber').focus();
//			});
//			return;
//		}
		if(parseFloat($('#txtfeepaid')[0].value) + parseFloat(discountamount) <= parseFloat($('#txtnetpayable')[0].value))
		{
		    if (parseFloat($('#txtrefund')[0].value) != "0" || parseFloat($('#txtrefund')[0].value != "0.00")) {
			    jAlert('Refund fee should be 0.', 'Information Message', function(r) {
				    $('#txtfeepaid').focus();
			    });
			    return;
		    }
		    if((parseFloat($('#txtfeepaid')[0].value) - parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#Hiddentotal')[0].value))
		    {
			    jAlert('Please enter amount.', 'Information Message', function(r) {
				    $('#txtfeepaid').focus();
			    });
			    return;
		    }
		    if ((parseFloat($('#Hiddentotal')[0].value) + parseFloat($('#hiddenuniformtotal')[0].value)) < parseFloat($('#txtfeepaid')[0].value)) {
			    if (parseFloat($('#txtfeepaid')[0].value + ".00") > parseFloat($('#txtnetpayable')[0].value)) {
				    jAlert('Please enter amount.', 'Information Message', function(r) {
					    $('#txtfeepaid').focus();
				    });
				    return;
				}

		   }
		}
		if(($('#hiddenuniformsize')[0].value == $('#ddluniformsize option:selected').text()) && ($('#hiddenuniformid')[0].value == $('#ddluniformtype option:selected').val() ))
		{
			jAlert('Uniform for that size not remaining.', 'Information Message', function(r) {
					$('#hiddenuniformsize').focus();
				});
				return;
		}
		if(parseFloat($('#txtfeepaid')[0].value) == 0 || parseFloat($('#txtfeepaid')[0].value) == "")
		{
		    jAlert('Please enter amount.', 'Information Message', function(r) {
				$('#txtfeepaid').focus();
			});
			return;
		}
//		if(parseFloat($('#txtfeepaid')[0].value) > parseFloat($('#txtnetpayable')[0].value))
//		    $('#txtfeepaid')[0].value = $('#txtnetpayable')[0].value;
		    
		if(parseFloat($('#txttrustdiscount')[0].value) != "0" || parseFloat($('#txttrustdiscount')[0].value) != "0.00")
			Trustdiscount = $('input[name=radiobuttonType]:checked').val();
		else
			Trustdiscount = 0 ;
		if(parseFloat($('#txtitfee')[0].value) == "0" || parseFloat($('#txtitfee')[0].value) == "0.00")
			$('#txtlabmonth')[0].value = "0.00";
		if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == true)
			Exam=1+ ","+2;
		else if($('#chkstatus1').prop("checked") == true && $('#chkstatus2').prop("checked") == false)
			Exam=1;
		else
			Exam=0;
		var cancel_admission = 0;
		if ($('#chkcanceladmsion')[0].checked == true)
			cancel_admission = 1;
		else
			cancel_admission = 0;
		var Isdiscount = 0;
		if ($('#chkdiscount')[0].checked)
			Isdiscount = 1;
		if(parseFloat($('#txtmonthfee')[0].value)== "0.00" || parseFloat($('#txtmonthfee')[0].value)== "0")
			$('#txtnoofmonth')[0].value = "0";
		
		$('#btnsubmit').attr('disabled', 'disabled');

		var ListDetails = [$('#txtapplicant')[0].value, //0
		   $('#txtsurname')[0].value,
		   $('#txtname')[0].value,
		   $('#txtfathername')[0].value, //3
		   $('#ddlbatch option:selected').val(),
		   $('#txtgrnumber')[0].value,
		   $('#txtformnumber')[0].value, //6
//               $('#txttotalfee')[0].innerText
			$('#txttotalfee')[0].innerText,
		   $('#txttrustdiscount')[0].value,
		   $('#txtnetpayable')[0].value, //9
		   $('#txtfeepaid')[0].value,
		   $('#txtbalance')[0].value,
		   $('#txtchequeno')[0].value, //12
		   $('#txtchequedate')[0].value,
		   null,
		   $('#txtbankname')[0].value, //15
		   $('#txtbranch')[0].value,
		   $('#txtreceiptno')[0].value,
		   $('input[name=name="Chknewupdate"]:checked').val(), //18
		   $('#hiddenAmount')[0].value,
		   $('#hiddenDate')[0].value,
		   $('#txtrollnumber')[0].value, //21
		   $('#HiddenPhoto')[0].value,
		   $('#txtdate')[0].value,
		   $('#ddlclass option:selected').text(), //24
		   $('#ddldivision option:selected').text(),
		   $('#txtadmissionfee')[0].value,
		   $('#txtmonthfee')[0].value, //27
		   $('#txttermfeei')[0].value,
		   $('#txtitfee')[0].value,
		   $('#txtmaterial')[0].value, //30
		   $('#txtidcardfee')[0].value,
		   $('#txtnoofmonth')[0].value,
		   $('#ddluniformtype option:selected').val(), //33
		   $('#txtuniformfee')[0].value,
		   $('#txtuniformnoofset')[0].value,
		   $('#ddlbooktype option:selected').val(), //36
		   $('#txtbookfee')[0].value,
		   $('#txtbookset')[0].value,
		   Isdiscount, //39
		   $('#ddluniformsize option:selected').text(),
		   0,//$('#txttuitionfee')[0].value,
		   $('#txttermfeeii')[0].value, //42
		   $('#txtotherFee')[0].value,
		   cancel_admission,
		   $('#Hiddennoofset')[0].value,
		   $('#txtbookfees')[0].value,//46
		   $('#txtsports')[0].value,
		   $('#txtactivities')[0].value,//48
		   Trustdiscount,
		   $('#txtformfee')[0].value,//50
//               duration
		   $('#txtlabmonth')[0].value,
		   $('#txtdevelopment')[0].value,//52
		   Exam,
		   $('#Hiddentotal')[0].value,
		   extraamount,
		   $('#txtnote')[0].value
		   ];
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax
		({
			type: "POST",
			data: jsonText,
			url: "EntryPage.aspx/InsertupdateAdmissionForm",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
			debugger;
				if (msg.d != "") 
				{
					if (msg.d.toLowerCase() != "error") 
					{
						if (msg.d != "null" && msg.d != null) 
						{
							if (msg.d == "-2") 
							{
								jAlert('Student already exists or form no. already exists .', 'Information Message', function(r) {
									$('#txtapplicant').focus();
								});
							}
							else if (msg.d == "-4") {
							    jAlert('Max number of student admitted into selected Section.', 'Information Message', function (r) {
									$('#ddlbatch').focus();
								});
							}
							else if (msg.d == "-1" || msg.d == "0") {
								jAlert('Record not inserted,please contact to administrator.', 'Information Message', function(r) {

									$('#ddlbatch').focus();
								});
							}
							else 
							{
								switch ($('input[name=Chknewupdate]:checked').val())
								{
									case "1":
										jAlert('Admission fee inserted. Receipt Number:' + msg.d, 'Information Message', function(r) {
											$('#txtreceiptno')[0].value = msg.d;
											$('#btnview').prop('disabled', null);
											$('#btnview').focus();
											if ($('#txtapplicant')[0].value.toLowerCase() == "new") 
											{
												$('#btnstudent').show();
											}
										});
										break;
									case "2":
										jAlert('Admission fee updated.', 'Information Message', function(r) {
											$('#btnview').prop('disabled', null);
											$('#btnview').focus();
										});
										break;
									default:
										jAlert('Admission fee  not updated.', 'Information Message', function(r) {

										});
										break;
								}
							}
						}
						else {
							jAlert('Error occured, please restart the application.', 'Error Message', function(r) {
								$('#txtapplicant').focus();
							});
							return;
						}
					}
					else {
						jAlert('Error occured while inserting Admission fee  details', 'Error Message', function(r) {
						});
						return;
					}
				}
				else {
					jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
					});
					return;
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
			}
		});
	}
	function ShowmodaldialogueBox() 
	{
		if ($('#SelectRecipt option:selected').val() == 0) {
			jAlert('Please Select Receipt to Print:', 'Information Message', function(r) {
			});
			return;
		}
		$.ajax({
			type: "POST",
			url: "EntryPage.aspx/ViewFile",
			data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',currentmonth:'" + $('#txtnoofmonth')[0].value + "',val:'" + $('#SelectRecipt option:selected').val() + "',radio: '" + $('input[name=radiobuttonType]:checked').val() + "'}",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function() 
			{
				if ($('#SelectRecipt option:selected').val() == 1)
					window.open('../Entry/ReceiptViewer.aspx?FileName=admissionreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
				else if ($('#SelectRecipt option:selected').val() == 3)
					window.open('../Entry/ReceiptViewer.aspx?FileName=Charitablereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
				else if ($('#SelectRecipt option:selected').val() == 2)
					window.open('../Entry/ReceiptViewer.aspx?FileName=UniformandBookreceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');

			},
			error: function() {
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}
	function fnclick() 
	{
		window.location = '../master/studentmaster.aspx?formno=' + $('#txtformnumber')[0].value;
	}
	function ValidateAlpha(evt)
	{
		var keyCode = (evt.which) ? evt.which : evt.keyCode
		if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
		 
		return false;
			return true;
	}
	function onblurCalculation(fld) {
	    debugger;
	    if($('#Hiddenbatchtotal')[0].value == "")
			$('#Hiddenbatchtotal')[0].value = "0";
	    if($('#Hiddentotal')[0].value == "")
			$('#Hiddentotal')[0].value = "0";
	    if($('#ddlcomputermonth')[0].value == "1")
	    {
			if(parseInt($('#txtlabmonth')[0].value) > "12")
			{
				jAlert('Total no of Month 12.', 'Information Message', function(r) {
					$('#txtlabmonth').focus();
				});
				return;
			}
	    }
	    else if($('#ddlcomputermonth')[0].value == "2")
	    {
			if(parseInt($('#txtlabmonth')[0].value) > "4")
			{
				 jAlert('Total no of Month 4.', 'Information Message', function(r) {
					$('#txtlabmonth').focus();
				});
				return;
			}
	    }
	    else if($('#ddlcomputermonth')[0].value == "3")
	    {
			if(parseInt($('#txtlabmonth')[0].value) > "2")
			{
				 jAlert('Total no of Month 2.', 'Information Message', function(r) {
					$('#txtlabmonth').focus();
				});
				return;
			}
	    }
	    else if($('#ddlcomputermonth')[0].value == "4")
	    {
			if(parseInt($('#txtlabmonth')[0].value) > "1")
			{
				 jAlert('Total no of Month 1.', 'Information Message', function(r) {
					$('#txtlabmonth').focus();
				});
				return;
			}
	    }
		if (fld.id == "txtnoofmonth" || fld.id == "txtuniformnoofset") 
		{
			if (fld.value == "")
				fld.value = "1";
			$('#txtfeepaid').focus();
		}
		else {
			if (fld.value == "")
				fld.value = "0.00";
}

if ($('#txtnoofmonth')[0].value != "0" && $('#txtnoofmonth')[0].value != null) {
    $('#txtmonthfee')[0].value = parseInt(parseInt($('#hiddenmonthfee')[0].value) * parseInt($('#txtnoofmonth')[0].value));
}
else {
    $('#txtmonthfee')[0].value = 0.00;
}
if ($('#txtlabmonth')[0].value != "0" && $('#txtlabmonth')[0].value != null) {
    $('#txtitfee')[0].value = parseInt(parseInt($('#hiddenitlabfee')[0].value) * parseInt($('#txtlabmonth')[0].value));
}
else {
    $('#txtitfee')[0].value = 0.00;
}
		var totalamount;
		totalamount = parseFloat($('#txtadmissionfee')[0].value == "" ? "0" : $('#txtadmissionfee')[0].value) +
//                      parseFloat($('#txttuitionfee')[0].value == "" ? "0" : $('#txttuitionfee')[0].value) +
						parseFloat($('#txtformfee')[0].value == "" ? "0" : $('#txtformfee')[0].value) +
						(parseFloat($('#txtmonthfee')[0].value == "" ? "0" : $('#hiddenmonthfee')[0].value) *
													parseInt($('#txtnoofmonth')[0].value) +
					parseFloat($('#txttermfeei')[0].value == "" ? "0" : $('#txttermfeei')[0].value) +
					parseFloat($('#txttermfeeii')[0].value == "" ? "0" : $('#txttermfeeii')[0].value) +
					parseFloat($('#txtitfee')[0].value == "" ? "0" : $('#hiddenitlabfee')[0].value) * parseFloat($('#txtlabmonth')[0].value) +
					parseFloat($('#txtmaterial')[0].value == "" ? "0" : $('#txtmaterial')[0].value) +
					parseFloat($('#txtidcardfee')[0].value == "" ? "0" : $('#txtidcardfee')[0].value) +
					parseFloat($('#txtotherFee')[0].value == "" ? "0" : $('#txtotherFee')[0].value) +
					parseFloat($('#txtcharitablefee')[0].value == "" ? "0" : $('#txtcharitablefee')[0].value) +
					parseFloat($('#txtbookfees')[0].value == "" ? "0" : $('#txtbookfees')[0].value) +
					parseFloat($('#txtdevelopment')[0].value == "" ? "0" : $('#txtdevelopment')[0].value) +
					parseFloat($('#txtsports')[0].value == "" ? "0" : $('#txtsports')[0].value) +
					parseFloat($('#txtactivities')[0].value == "" ? "0" : $('#txtactivities')[0].value) +
					(parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
					parseInt($('#txtuniformnoofset')[0].value == "" ? "0" : $('#txtuniformnoofset')[0].value)) +
					(parseInt($('#txtbookfee')[0].value == "" ? "0" : $('#txtbookfee')[0].value) *
					parseInt($('#txtbookset')[0].value == "" ? "0" : $('#txtbookset')[0].value))) ;
		var uniformtotal=(parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
						parseInt($('#txtuniformnoofset')[0].value == "" ? "0" : $('#txtuniformnoofset')[0].value)) +
						(parseInt($('#txtbookfee')[0].value == "" ? "0" : $('#txtbookfee')[0].value) *
						parseInt($('#txtbookset')[0].value == "" ? "0" : $('#txtbookset')[0].value));
		$('#hiddenuniformtotal')[0].value =	uniformtotal;	
		$('#txtnetpayable')[0].value = totalamount + ".00";    
		$('#txttotalfee')[0].innerHTML = parseFloat($('#Hiddenbatchtotal')[0].value) ;
		$('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
		if((parseFloat($('#txtfeepaid')[0].value) == parseFloat($('#txtnetpayable')[0].value)) || (parseFloat($('#txtfeepaid')[0].value) < parseFloat($('#txtnetpayable')[0].value)))
		{
		    RadioMenu();
		    $('#txtbalance')[0].value = parseFloat(parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount)) - parseFloat($('#txtfeepaid')[0].value);
		    if((parseFloat(totalamount)- parseFloat(uniformtotal) - parseFloat(discountamount)) < parseFloat($('#txtcharitablefee')[0].value))
		    {
		            jAlert('Please enter no of tuition month.', 'Information Message', function(r) {
					    $('#txtnoofmonth').focus();
					    onblurCalculation();
				    });
				    return;
		    }
			if (parseFloat($('#txtfeepaid')[0].value) > parseFloat($('#txtnetpayable')[0].value) && (parseFloat($('#txttrustdiscount')[0].value) == "0" || parseFloat($('#txttrustdiscount')[0].value) == "0.00")) 
			{
				if (parseFloat($('#txtfeepaid')[0].value + ".00") > parseFloat($('#txtnetpayable')[0].value)) 
				{
					jAlert('Please enter proper amount.', 'Information Message', function(r) {
						$('#txtfeepaid').focus();
					});
					return;
				}
			}
			if (((parseFloat($('#txtfeepaid')[0].value) + parseFloat(discountamount)) > parseFloat($('#txtnetpayable')[0].value)) && (parseFloat($('#txttrustdiscount')[0].value) != "0.00")) {
					jAlert('Please enter proper amount.', 'Information Message', function(r) {
						$('#txtfeepaid').focus();
					});
					return;
			}
		    $('#txtbalance')[0].value = parseFloat(parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount)) - parseFloat($('#txtfeepaid')[0].value);
		    if(parseInt($('#txtbalance')[0].value) < 0)
		    $('#txtbalance')[0].value="0.00";
		}
		if(parseFloat($('#txtfeepaid')[0].value) > parseFloat($('#txtnetpayable')[0].value))
		{
		    $('#radioamount').prop('disabled',true);
			$('#radiopercent').prop('disabled',true);
		    $('#txttrustdiscount').prop('disabled',true);
		    $('#txtbalance')[0].value="0.00";
		    extraamount = parseFloat($('#txtfeepaid')[0].value) - parseFloat($('#txtnetpayable')[0].value);
		    $('#txtrefund')[0].value = parseFloat(extraamount);
		}

	}
	function OnDropdownChange(control) 
	{
		if (control.value != "0") 
		{
			if (control.id != "ddluniformtype" || control.id != "ddlbooktype") 
			{
				if ($('#txtapplicant')[0].value == "") {
					jAlert('Please enter student code', 'Information Message', function(r) {
						$('#txtapplicant').focus();
					});
					return;
				}
				if ($('#ddlbatch option:selected').val() == "0") {
				    jAlert('Please select Section.', 'Information Message', function (r) {
						$('#ddlbatch').focus();
					});
					return
				}
				if ($('#ddlclass option:selected').val() == "0") {
					jAlert('Please select standard', 'Information Message', function(r) {
						$('#ddlclass').focus();
					});
					return;
				}
			}
			if (control.id == "ddluniformtype") {
				fnGetSize();
				$('#txtbookset').focus();
			}
			if (control.id == "ddlbooktype") {
				fnGetbookfees();
			}
		}
		else 
		{
			if($('#ddluniformtype')[0].value == "0")
			{
				$('#txtuniformfee')[0].value = "0.00";
				$('#txtuniformnoofset')[0].value = "1";
			}
			if($('#ddlbooktype')[0].value == "0")
			{
				$('#txtbookfee')[0].value = "0.00";
				$('#txtbookset')[0].value = "1";
			}
		}
	}
	function fnGetbookfees() {
	    debugger;
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetBookFees",
			data: "{Booktype:'" + $('#ddlbooktype option:selected').val() + "',class_id:'" + $('#ddlclass option:selected').val() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d == "0" || msg.d == "0.00") {
					jAlert('Record Not Found Please Create Book Master.', 'Error Message', function(r) {
						$('#txtbookfee')[0].value = "0.00";
					});
					return;
				}
				else
					$('#txtbookfee')[0].value = msg.d;
			},
			error: function() {
			}
		});
	}
	function fnGetuniformfees() 
	{
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetUniformFees",
			data: "{Uniformtype:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddluniformsize option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d == "0" || msg.d == "0.00") {
					jAlert('Record Not Found. Please create uniform master.', 'Error Message', function(r) {
						$('#txtuniformfee')[0].value = "0.00";
					});
					return;
				}
				else {
					$('#txtuniformfee')[0].value = msg.d;
				}
			},
			error: function() {
			}
		});
	}
	function fnGetSize(selectvals, val) 
	{
		var UniformTypeID;
		if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
			UniformTypeID = $('#ddluniformtype option:selected').val();
		}
		else {
			UniformTypeID = val;
			if (val == 0)
				UniformTypeID = $('#ddluniformtype option:selected').val();
		}
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetSize",
			data: "{UniformTypeID:'" + UniformTypeID + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) {
					$('#ddluniformsize').get(0).options.length = 0
					$('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
					$.each(msg.d, function(index, item) {
						$('#ddluniformsize').get(0).options[$('#ddluniformsize').get(0).options.length] = new Option(item.size, item.size);
					});
					$('#ddluniformsize').bind("change", function() {
						if ($(this).val() != "0") {
							GetUniformAlert();
							fnGetuniformfees();
						}
					});
					$('#ddluniformsize').val(selectvals);
				}
				else {

				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddluniformsize').focus();
				});
				return;
			}
		});
	}
	function GetUniformAlert() 
	{
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetUniformAlert",
			data:"{uniform:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddluniformsize option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) 
					{
						if (msg.d.length > 0) 
						{
							  $('#hiddenuniform')[0].value=msg.d[0].UniformType;
							  $('#hiddenuniformid')[0].value=msg.d[0].ID;
							  $('#hiddenuniformsize')[0].value=msg.d[0].Source;
							  $('#hiddenuniformset')[0].value=msg.d[0].num;
							 if(msg.d[0].num <= 20)
							 {
								jAlert("Uniform Stock Remaing:\t"+ msg.d[0].num + "<br/> Uniform Type:\t "+ msg.d[0].UniformType + "<br/> Uniform Size:\t "+ msg.d[0].Source +"","information message" , function(r) 
								{
								  
								});
							 }
							 if(msg.d[0].num == 0)
							 {
								$('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
								$('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
							 }
						}
					}
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddluniformtype').focus();
				});
				return;
			}
		});
	}
	function fnGetUniformType(selectval) 
	{
		var val = 0;
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetUniformType",
			data: "{}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					$('#ddluniformtype').get(0).options.length = 0
					$('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
					$.each(msg.d, function(index, item) {
						$('#ddluniformtype').get(0).options[$('#ddluniformtype').get(0).options.length] = new Option(item.UniformType, item.ID);
					});
					$('#ddluniformtype').bind("change", function() {
						if ($(this).val() != "0") {
							fnGetSize(selectval, val);
						}
					});
					$('#ddluniformtype').val(selectval);
				}
				else {
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddluniformtype').focus();
				});
				return;
			}
		});
	}
	function OnCheckBoxChange(control) 
	{   
		if ($('#ddlbatch option:selected').val() == "0") {
		    jAlert('Please select Section', 'Information Message', function (r) {
				$('#ddlbatch').focus();
				control.checked = false;
			});
			return;
		}
		if (control.checked) 
		{
			$('#chkstatus').prop('disabled',true);
			$('#chkstatus1').prop('disabled',true);
			$('#chkstatus2').prop('disabled',true);
			$('#txtmonthfee')[0].value = "0";
			$('#txtnoofmonth')[0].value = "0";
			$('#txtadmissionfee')[0].value = "0.00";
			$('#txtformfee')[0].value = "0.00";
			$('#txttrustdiscount').attr('disabled', 'disabled');
			$('#txtmonthfee')[0].value = "0.00";
			$('#ddlcomputermonth').val("0");
			$('#txtmaterial')[0].value = "0.00";
			$('#txtotherFee')[0].value = "0.00";
			$('#txtbookfees')[0].value = "0.00";
			$('#Hiddentotal')[0].value = "0.00";
			$('#txtdevelopment')[0].value="0.00";
			$('#txtsports')[0].value = "0.00";
			$('#txtactivities')[0].value = "0.00";
			$('#txtuniformnoofset')[0].value = "1";
			$('#hiddenIDcard')[0].value= "0.00";
			$('#txtidcardfee')[0].value = "0.00";
			$('#txtcharitablefee')[0].value = "0.00";
			$('#txttermfeei')[0].value = "0.00";
			$('#txttermfeeii')[0].value = "0.00";
			$('#txtitfee')[0].value = "0.00";
			$('#txtnoofmonth')[0].value = "0";
			$('#txtlabmonth')[0].value="0";
			$('#txtnetpayable')[0].value = "0.00";
			$('#txtfeepaid')[0].value = "0";
			$('#txtbalance')[0].value = "0";
		}
		else {
			$('#txtnoofmonth')[0].value = "1";
			$('#txtlabmonth')[0].value="1";
			$('#txttrustdiscount').attr("disabled", null);
			$('#chkstatus').prop('disabled',null);
			$('#chkstatus1').prop('disabled',null);
			$('#chkstatus2').prop('disabled',null);
			fngetClassDetails();
			fnGetExistingDetails();
		}
	}
	function DeleteReceipt() 
	{
		jAlert('Do you want to Delete this Receipt Number:', 'ConfIrm Message', function(r) {
			PromptAlert();
		});
	}
	function PromptAlert() 
	{
		jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r) {
			if (r) {
				DeleteNewAdmissionRecept();
				fndeleteClass(strClassID, strBatchID);
			}
		});
	}
	function DeleteNewAdmissionRecept() 
	{
		if ($('#txtapplicant')[0].value == "") {
			jAlert('Please enter student code', 'Information Message', function(r) {
				$('#txtapplicant').focus();
			});
			return;
		}
		if ($('#txtrollnumber')[0].value == "") {
			jAlert('Please enter Roll Number', 'Information Message', function(r) {
				$('#txtrollnumber').focus();
			});
			return;
		}
		if ($('#ddldivision')[0].value == "") {
			jAlert('Please select division', 'Information Message', function(r) {
				$('#ddldivision').focus();
			});
			return;
		}
		if ($('#txtreceiptno')[0].value == "") {
			jAlert('Please enter receipt no', 'Information Message', function(r) {
				$('#txtreceiptno').focus();
			});
			return;
		}
//		if ($('#txtformnumber')[0].value == "") {
//			jAlert('Please enter form no', 'Information Message', function(r) {
//				$('#txtformnumber').focus();
//			});
//			return;
//		}
		if ($('#ddlbatch option:selected').val() == "0") {
		    jAlert('Please select Section', 'Information Message', function (r) {
				$('#ddlbatch').focus();
			});
			return;
		}
		if ($('#ddlclass option:selected').val() == "0") {
			jAlert('Please select standard.', 'Information Message', function(r) {
				$('#ddlclass').focus();
			});
			return;
		}
		$.ajax({
			type: "POST",
			url: "EntryPage.aspx/DeleteNewAdmssion",
			data: "{Applicant:'" + $('#txtapplicant')[0].value + "',ReceiptNo:'" + $('#txtreceiptno')[0].value + "',BatchID:'" + $('#hiddenBatchID')[0].value + "',Classid:'" + $('#ddlclass option:selected').val() + "',Roll_Number:'" + $('#txtrollnumber')[0].value + "',Division:'" + $('#ddldivision option:selected').text() + "',admissiontype:'" + $('#txtapplicant')[0].value + "',form_number:'" + $('#txtformnumber')[0].value + "'}",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "0" || msg.d != "0.00") {
					jAlert('New Admission record Deleted.', 'Information Message', function(r) {
						OnRadioClick(2);
					});
					return;
				}
				else {
					jAlert('Record not Deleted.', 'Information Message', function(r) {
					});
					return;
				}
			},
			error: function() {
			}
		});
	}
	function divstudent() 
	{
		var totalremainingstud = $('#hiddenAmount')[0].value;
		$.ajax({
			type: "POST",
			url: "EntryPage.aspx/divstudent",
			data: "{rollnumber:'" + $('#txtrollnumber')[0].value + "'}",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (totalremainingstud >= 0) {
					totalremainingstud -= $('#rollnumber')[0].value;
					jAlert("Total student remaining:" + totalremainingstud, function(r) {

					});
				}
				else {
					jAlert("Student Distribution are full:" + totalremainingstud, function(r) {

					});
				}
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
			}
		});
	}
	function checkLength(el) 
	{
	  if (el[0].value.length != 6) 
	  {
		jAlert('please enter 6 digit value.', 'Information Message', function(r) 
		{
				$('#txtchequeno').focus();
		});
		return;
	  }                         
	}
	function fngetClassDetails() 
	{
		$.ajax
		({
			type: "POST",
			url: "EntryPage.aspx/GetClassDetails",
			data: "{Batchcode:'" + $('#ddlbatch option:selected').val() + "',Class:'" + $('#ddlclass option:selected')[0].text + "',Code:'" + $('#txtapplicant')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg)
			{
				if (msg.d.length > 0) {
					AssignvalueTextBoxes(msg.d[0]);
				}
				else {
				}
			},
			error: function(msg) {
				jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
					$('#ddluniformtype').focus();
				});
				return;
			}
		});
	}
    function RadioMenu()
	{   
	    if(parseFloat($('#txttrustdiscount')[0].value) == "0" || $('#txttrustdiscount')[0].value == "")
	    discountamount = 0;
	    $('#txtrefund')[0].value="0.00";
		if($('input[name=radiobuttonType]:checked').val() == "1")
		{
			if($('#txttrustdiscount')[0].value!="0.00" && $('#txttrustdiscount')[0].value!="0")
			{
				var  totalAmount = parseFloat($("#txttotalfee")[0].innerHTML);
				var specialamount = $('#txttrustdiscount')[0].value;
				discountamount = parseFloat(specialamount);
				$('#tdremarks').empty();
			}
		}
		if($('#txttrustdiscount')[0].value=="0.00" || $('#txttrustdiscount')[0].value=="0")
		{
			$('#txtbalance')[0].value=parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
			$('#tdremarks').empty();
		}
		if($('input[name=radiobuttonType]:checked').val() == "2")
		{
			{
				if($('#txttrustdiscount')[0].value!="0.00" && $('#txttrustdiscount')[0].value!="0")
				{
					var  totalAmount = parseFloat($("#txttotalfee")[0].innerHTML);
					var specialamount = $('#txttrustdiscount')[0].value;
					var discount = ((parseFloat(specialamount) / 100) * parseFloat(totalAmount))
					discountamount = parseFloat(discount);
					$('#tdremarks')[0].innerHTML="This Student Is Discount for "+specialamount+" %";
				}
			}
		}
		if($('#txttrustdiscount')[0].value!="0.00" && $('#txttrustdiscount')[0].value!="0")
		{
		    if(parseFloat(discountamount) >= parseFloat($("#txtnetpayable")[0].value))
		    {
		        $('#txtrefund')[0].value = parseFloat(discountamount) - parseFloat($("#txtnetpayable")[0].value);
		    }
		    else
		    {
		        $('#txtrefund')[0].value="0.00";
		    }   
			$('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat(discountamount) - parseFloat($('#txtfeepaid')[0].value);
			if(parseInt($('#txtbalance')[0].value) < 0)
			$('#txtbalance')[0].value="0.00";
			if(parseFloat($('#txtrefund')[0].value) != "0.00" || parseFloat($('#txtrefund')[0].value) != "0")
			{
				jAlert('Refund should be 0','Information Message',function()
				{
					$('#ddluniformtype').attr("disabled", true);
					$('#ddluniformsize').attr("disabled", true);
					$('#ddlbooktype').attr("disabled", true);
				});
			}else
			{
				$('#ddluniformtype').attr("disabled", null);
				$('#ddluniformsize').attr("disabled", null);
				$('#ddlbooktype').attr("disabled", null);
			}
		}
}



//Check Duplicate Student Name.
function fnduplicatename() {
    var ListItem = [$('#txtsurname')[0].value, $('#txtname')[0].value, $('#txtfathername')[0].value];
    var jsonText = JSON.stringify({ ilist: ListItem });
    $.ajax({
        type: "POST",
        data: jsonText,
        url: "EntryPage.aspx/CheckDuplicateName",
        dataType: "json",
        contentType: "application/json;charset=utf-8",
        success: function (msg) {
            if (msg.d.length > 0) {
                debugger;
                if (msg.d == "100") {
                    jConfirm("Name is already exists ! ", "Information Message", function (t) {
                        if (!t) {
                            debugger;
                            return;
                        }
                        else {
                            debugger;
                            alert();
                        }
                    });
                }
                else if (msg.d == "200") {

                }
            }
        },
        error: function (r) {

        }
    });
}
function alert() {
    jAlert("Are You Sure to Continue", "Confirmation Message", function (r) {
        return;
    });
}


function getImagePath(control) {
     debugger;
    $.ajax
	   	({
		    type: "POST",
		    url: "EntryPage.aspx/ImagePath",
		    data: "{studentcode:'" + control + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            if (msg.d == "../Images/Student/NoPhoto.jpg") {
		                $('#img')[0].src = "../Images/Student/NoPhoto.jpg";
		            }
		            else {
		                $('#img1')[0].src = msg.d;
		            }
		        }
		    },
		    error: function (r) {
		    }
		});
}


function RadioMenu1(control) {
    debugger;
    if (control.value == 1) {
        $('#txtbank').hide();
        $('#txtdd').hide();
    }
    if (control.value == 2) {
        $('#txtbank').show();
        $('#txtdd').show();
    }
}


    </script>
<input type="hidden" id="hiddenuniformtotal" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformsize" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformid" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformset" enableviewstate="true" />
    <input type="hidden" id="hiddenuniform" enableviewstate="true" />
    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenIDcard1" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddebterm1" enableviewstate="true" />
    <input type="hidden" id="hiddebterm2" enableviewstate="true" />
    <input type="hidden" id="hiddenIDcard" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <input type="hidden" id="Hiddennoofset" enableviewstate="true" />
    <input type="hidden" id="Hiddentotal" enableviewstate="true" />
    <input type="hidden" id="Hiddenbatchtotal" enableviewstate="true" />
     <input type="hidden" id="hiddenmonthfee" enableviewstate="true" />
     <input type="hidden" id="hiddenitlabfee" enableviewstate="true" />
    <%--<input type="hidden" id="hiddenfee" enableviewstate="true" />--%>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Data Entry >> Student Admission </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table id="table1" style="width: 100%;" class="data-table">
            <tbody>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Date&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:133px" class="inputText" />
                    </td>
                    <td align="left" colspan="3" rowspan="2" class="Label">
                        <div>
                            <font color="red">Enter student code for existing student details and NEW for new student
                                addmission in applicant textbox.</font></div>
                        <div id="divtransfer" style="color: Red; font-weight: bold;">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label" style="width: 270px">
                        Receipt No&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtreceiptno" onfocus="DoFocus(this);"  onblur="onBlurvalidation(this);"
                            class="inputText" readonly="readonly" value="0" style="width:133px"/>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px;">
                        Applicant&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px;">
                        <input id="txtapplicant" onfocus="DoFocus(this);" onblur="StudentCodeValidation(this);"
                            class="inputText" style="width:133px"/>
                    </td>
                    <td style="width: 269px;" align="center">
                        <input id="txtsurname" onfocus="DoFocus(this);" class="inputText" onblur="DoBlur(this);" style="background-color: #FFFFCC;"
                          onKeyPress="return ValidateAlpha(event);"   />
                    </td>
                    <td style="width: 50px;" align="center">
                        <input id="txtname" onfocus="DoFocus(this);" class="inputText" onblur="DoBlur(this);" style="background-color: #FFFFCC;"
                          onKeyPress="return ValidateAlpha(event);"   />
                    </td>
                    <td style="width: 50px;" align="center">
                        <input id="txtfathername" onfocus="DoFocus(this);" class="inputText" onblur="DoBlur(this);" style="background-color: #FFFFCC;"
                          onKeyPress="return ValidateAlpha(event);"   />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                    </td>
                    <td align="center" style="width: 269px">
                        SurName&nbsp;&nbsp;
                    </td>
                    <td align="center">
                        Student Name&nbsp;&nbsp;
                    </td>
                    <td align="center">
                        Father Name&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Section Code&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <select id="ddlbatch" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                    </td>
                    <td class="Label" id="tdbatchfor" style="width: 269px">
                    </td>
                    <td rowspan="15" colspan="2" align="left">
                        <table style="width: 100%; border: 1px solid black;">
                            <tr>
                                <td class="Label" align="right">
                                    Admission Fee&nbsp;
                                </td>
                                <td align="left">
                                    <input id="txtadmissionfee" style="background-color: Transparent;" class="inputText"
                                        onkeydown="fnNumericvalidation(this);" disabled="disabled" value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    Form Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtformfee" style="background-color: Transparent;" class="inputText"
                                        onkeydown="fnNumericvalidation(this);" disabled="disabled" value="0.00"  onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    Tuition Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtmonthfee" style="background-color: Transparent;" class="inputText"
                                        onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled"  onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                            
                                <td class="Label" align="right">
                                  <input type="checkbox" id="chkstatus12" />
                                    Term Fee I&nbsp;
                                </td>
                                <td>
                                    <input id="txttermfeei" style="background-color: Transparent;" class="inputText" disabled="disabled"
                                        onkeydown="fnNumericvalidation(this);"  value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                <input type="checkbox" id="chkstatus" />
                                    Term Fee II&nbsp;
                                </td>
                                <td>
                                    <input id="txttermfeeii" class="inputText" style="background-color: Transparent;" disabled="disabled"
                                        onkeydown="fnNumericvalidation(this);" value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    I.T(LAB)&nbsp;
                                </td>
                                <td>
                                    <input id="txtitfee" class="inputText" style="background-color: Transparent;" disabled="disabled"
                                        onkeydown="fnNumericvalidation(this);"  value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    Fee Type&nbsp;
                                </td>
                                <td>
                                    <select style="width: 150px;" id="ddlcomputermonth" disabled="disabled">
                                        <option value="0">SELECT</option>
                                        <option value="1">MONTHLY</option>
                                        <option value="2">QUARTERLY</option>
                                        <option value="3">HALF YEARLY</option>
                                        <option value="4">YEARLY</option>
                                    </select>
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="Label" align="right">
                                    Fee Type&nbsp;
                                </td>
                                <td>
                                    <select style="width: 130px;" id="ddlcomputermonth" disabled="disabled">
                                        <option value="0">SELECT</option>
                                        <option value="1">MONTHLY</option>
                                        <option value="2">QUARTERLY</option>
                                        <option value="3">HALF YEARLY</option>
                                        <option value="4">YEARLY</option>
                                    </select>
                                </td>
                            </tr>--%>
                            <tr>
                                <td class="Label" align="right">
                                    Miscellaneous
                                </td>
                                <td>
                                    <input id="txtmaterial" class="inputText" style="background-color: Transparent;" disabled="disabled"
                                        onkeydown="fnNumericvalidation(this);"  value="0.00" onblur="onblurCalculation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    I.D.Card/Calender&nbsp;
                                </td>
                                <td>
                                    <input id="txtidcardfee" style="background-color: Transparent;" class="inputText" disabled="disabled"
                                        onblur="onblurCalculation(this);" onkeydown="fnNumericvalidation(this);" value="0.00" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    Other Fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtotherFee" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                        class="inputText"  onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />
                                </td>
                            </tr>
                             <tr>
                                <td class="Label" align="right">
                                    Audio / Visual</td>
                                <td>
                                    <input id="txtactivities" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                      disabled="disabled"  class="inputText" disabled="disabled" onkeydown="fnNumericvalidation(this);" value="0.00" />
                                </td>
                            </tr>
                             <tr>
                                <td class="Label" align="right">
                    Sports&nbsp;</td>
                                <td>
                                    <input id="txtsports" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                        class="inputText"  onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled"/>
                                </td>
                            </tr>
                             <tr>
                                <td class="Label" align="right">
                                        Exam Fee&nbsp;<br />
                                        Sem-I
                                        <input type="checkbox" checked="checked" disabled="disabled" id="chkstatus1" value="1"/>
                                        Sem-II
                                        <input type="checkbox" checked="checked" disabled="disabled" id="chkstatus2" value="2"/>
                                </td>
                                <td>
                                    <input id="txtbookfees" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                        class="inputText"  onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled"/>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                   School (D.F)&nbsp;
                                </td>
                                <td>
                                    <input id="txtdevelopment" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                        class="inputText"  onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled"/>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    Tuition Month&nbsp;
                                </td>
                                <td>
                                    <input id="txtnoofmonth" value="0" onblur="onblurCalculation(this);" onkeydown="fnNumericvalidation(this);"
                                        class="inputText" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                    I.T(LAB) Month&nbsp;
                                </td>
                                <td>
                                    <input id="txtlabmonth" value="0" onblur="onblurCalculation(this);" onkeydown="fnNumericvalidation(this);"
                                        class="inputText" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right">
                                   Charitable fee&nbsp;
                                </td>
                                <td>
                                    <input id="txtcharitablefee" style="background-color: Transparent;" onblur="onblurCalculation(this);"
                                        class="inputText"  onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled"/>
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%; border: 1px solid black;">
                            <tr>
                                <td class="Label" align="right" width="120">
                                                                        &nbsp;Uniform Type</td>
                                <td width="120">
                                    <select style="width: 140px;" id="ddluniformtype" onchange="OnDropdownChange(this);">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    Size
                                </td>
                                <td width="120">
                                    <select style="width: 140px;" id="ddluniformsize">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    Uniform Fee</td>
                                <td width="120">
                                    <input id="txtuniformfee" style="width: 140px;" class="inputText" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" 
                                        width="125" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    No Of Sets</td>
                                <td width="120">
                                    <input id="txtuniformnoofset" style="width: 140px;" onkeydown="fnNumericvalidation(this);" value="1" onblur="onblurCalculation(this);"
                                        class="inputText" maxlength="3"  />
                                </td>
                            </tr>
                        </table>
                        <table style="width: 100%; border: 1px solid black;">
                            <tr>
                                <td class="Label" align="right" width="120">
                                                                        &nbsp;Book Type</td>
                                <td width="120">
                                    <select style="width: 140px;" id="ddlbooktype" onchange="OnDropdownChange(this);">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    Book Fee</td>
                                <td width="120">
                                    <input id="txtbookfee" style="width: 140px;" class="inputText" onkeydown="fnNumericvalidation(this);"
                                        value="0.00" disabled="disabled" onblur="onblurCalculation(this);" 
                                         />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    No Of Sets</td>
                                <td width="120">
                                    <input id="txtbookset" style="width: 140px;" 
                                        onkeydown="fnNumericvalidation(this);" value="1" onblur="onblurCalculation(this);"
                                        class="inputText" maxlength="3"  />
                                </td>
                            </tr>
                        </table>
                        <%--<table style="width: 100%; border: 1px solid black;">
                            <tr>
                                <td class="Label" align="right" width="120">
                                    Book Type&nbsp;&nbsp;
                                </td>
                                <td width="120">
                                    <select style="width: 130px;" id="ddlbooktype" onchange="OnDropdownChange(this);">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    Book Fee&nbsp;&nbsp;
                                </td>
                                <td width="120">
                                    <input id="txtbookfee" class="inputText" onkeydown="fnNumericvalidation(this);" 
                                        disabled="disabled" value="0.00"
                                        onblur="onblurCalculation(this);" width="125" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Label" align="right" width="120">
                                    No Of Sets&nbsp;&nbsp;
                                </td>
                                <td width="120">
                                    <input id="txtbookset" onkeydown="fnNumericvalidation(this);" value="1" onblur="onblurCalculation(this);"
                                        class="inputText" maxlength="2" width="125" />
                                </td>
                            </tr>
                        </table>--%>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" style="width: 205px">
                        <select id="ddlclass" style="width: 135px;" onchange="fngetClassDetails();">
                            <option value="0"> Select</option>
                        </select>
                    </td>
                    <td rowspan="4" align="center" style="width: 269px">
                        <img style="width: 120px; height: 120px; border: 1px dotted #1593c7;" alt="" id="img1"
                            src="../Images/boy_100x100.jpg" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Division&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" style="width: 205px">
                        <select id="ddldivision" style="width: 135px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        GR No&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            disabled="disabled" style="background-color: #FFFFCC;width:133px" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Roll No&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" style="width:133px" disabled="disabled" class="inputText" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Admission Form No&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtformnumber" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                            class="inputText" maxlength="6" style="width:133px" required/>
                            <%--<strong><font size="6" color="red">*</font></strong>--%>
                    </td>
                    <td class="Label" align="right" style="width: 269px;display:none;">
                        Is Cancel Student Admission&nbsp;&nbsp;
                        <input type="checkbox" id="chkcanceladmsion" name="chkcancel" disabled="disabled" />
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px">
                        Total Fee Amount&nbsp;&nbsp;
                    </td>
                    <td id="txttotalfee" style="width: 205px">
                        0.00
                    </td>
                    <td class="Label" align="right" style="width: 269px">
                        Net Fee Payable&nbsp;
                        <input id="txtnetpayable" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            disabled="disabled" style="background-color: #FFFFCC;" onkeydown="fnNumericvalidation(this);"
                            value="0.00" />
                    </td>
                    
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 270px; height: 45px;" >
                        Discount&nbsp; Amount <input type="radio" class="Label" checked="checked" value="1" id="radioamount" onclick="RadioMenu();" name="radiobuttonType"/>&nbsp;&nbsp; Percent&nbsp;<input type="radio" class="Label" value="2" id="radiopercent" onclick="RadioMenu();onblurCalculation(0)" name="radiobuttonType"/>
                        </td>
                        <td style="width: 205px; height: 45px;">
                        <input id="txttrustdiscount" onfocus="DoFocus(this);" onblur="RadioMenu(this);onblurCalculation(0);"
                            class="inputText"  onkeydown="fnNumericvalidation(this);" style="width:133px" value="0" />
                    </td>
                    
                    
                     <td class="Label" align="right" style="width: 269px; height: 45px;">
                        Fee Paid&nbsp;&nbsp;
                        <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            onkeydown="fnNumericvalidation(this);" class="inputText" value="0" />
                    </td>
                    
                   
                </tr>
                <tr>
                     <td class="Label" align="right" style="width: 270px">
                        Balance Payable&nbsp;&nbsp;
                        </td>
                        <td style="width: 205px">
                        <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            onkeydown="fnNumericvalidation(this);" style="width:133px" disabled="disabled" value="0.00" />
                    </td>
                    <td class="Label" align="right" style="width: 269px">
                       Refund Fee&nbsp;&nbsp;
                        <input id="txtrefund" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            onkeydown="fnNumericvalidation(this);" disabled="disabled"  class="inputText" value="0.00" />
                    </td>
                </tr>
                 <tr>
                <td></td>
                <td class="Label" align="right" style="width: 215px;">
                       Payment&nbsp;Cash
                        <input type="radio" class="Label" checked="checked" value="1" id="radio1" onclick="RadioMenu1(this);"
                            name="radiobuttonType1" />&nbsp;&nbsp; Cheque&nbsp;<input type="radio" class="Label"
                                value="2" id="radio2" onclick="RadioMenu1(this);" name="radiobuttonType1" />
                    </td>
                    <td></td>
                 </tr>
                <tr id="txtbank">
                    <td class="Label" align="right" style="width: 270px">
                        Cheque / DD No&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtchequeno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            onkeydown="fnNumericvalidation(this);" maxlength="6"  style="width:133px"/>
                    </td>
                    <td class="Label" align="right" style="width: 269px">
                        Date&nbsp;&nbsp;
                        <input id="txtchequedate" onfocus="DoFocus(this);" style="width:130px" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr id="txtdd">
                    <td class="Label" align="right" style="width: 270px">
                        Bank Name&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px">
                        <input id="txtbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width:133px" class="inputText" />
                    </td>
                    <td class="Label" align="right" style="width: 269px">
                        Branch&nbsp;&nbsp;
                        <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                    </td>
                </tr>
                <tr>
                 <td class="Label" align="right" style="width: 270px">
                       
                       Arrears&nbsp;&nbsp;
                       </td>
                        <td style="width: 205px">
                            <input id="txtarrears" disabled="disabled" class="form-control input-sm" onblur="onblurCalculation(this);"
                                style="width: 145px" onkeydown="fnNumericvalidation(this);" value="0.00" /></span></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="3" style="font-size: 12px;" align="center" class="Label">
                        <font color="red">If student have discount under RTE Act then only check the discount
                            checkbox. </font>Is Discount student:<input type="checkbox" id="chkdiscount" name="chkdiscount"
                                onclick="OnCheckBoxChange(this);" />
                    </td>
                </tr>
                <tr>
                <td class="Label" align="right" style="width: 270px" colspan="2" >
                    Currency No 
                    <%--<input type="text" id="txtnote" style="width:400px;" class="inputText" />--%>
                    <textarea  id="txtnote"  
                         cols="70"  rows="2" style="width: 60%;" ></textarea>
                </td>
                    <td class="Label"  align="right">
                        Receipt to Print: &nbsp;&nbsp;
                        <select id="SelectRecipt" style="width: 134px;">
                            <option value="1">Admission</option>
                            <option value="2">Uniform</option>
                            <option value="3">Charitable</option>
                        </select>
                    </td>
                </tr>
               
                <td colspan="3" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
                <tr>
                    <td colspan="3" align="right">
                        <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                        <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                            disabled="disabled" />
                        <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../Entry/EntryPage.aspx'" />
                        <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                            disabled="disabled" />--%>
                            <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                        <input class="button" id="btnstudent" value="UPDATE STUDENT MASTER" type="button"
                            onclick="fnclick();" style="display: none;" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</asp:Content>
