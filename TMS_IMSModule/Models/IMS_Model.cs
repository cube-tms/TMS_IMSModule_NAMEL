using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TMS_IMSModule.ApiServices;

namespace TMS_IMSModule.Models
{
    public class Media_data
    {
        public string media_name { get; set; }
        public string media_string { get; set; }
    }
    public class Transaction_Details
    {
        WebServiceManager apiCall = new WebServiceManager();
        Global gb = new Global();
        public string TransactionID { get; set; }
        public string Veh_type { get; set; }
        public string LaneNumber { get; set; }
        public string User_id { get; set; }
        public DateTime TDate { get; set; }
        public string TTime { get; set; }
        public string AVC_Class { get; set; }
        public string MethodOfPay { get; set; }
        public string VehicleNumber { get; set; }
        public decimal Fare { get; set; }
        public string Shift { get; set; }
        public string JourneyType { get; set; }
        public string TCAxles { get; set; }
        public decimal OverLoadedFare { get; set; }
        public decimal PenaltyFare { get; set; }
        public string TransactionDescription { get; set; }
        public string TagID { get; set; }
        public string OverrideReason { get; set; }
        public string OperationType { get; set; }
        public string OverrideClass { get; set; }
        public string IsDeleted { get; set; }
        public string AVCAxles { get; set; }
        public string WIMweight { get; set; }
        public string PermisibleWeight { get; set; }
        public string ResponceClass { get; set; }
        public string LocalTagInfo { get; set; }
        public string ValidatorRemark { get; set; }
        public string ANPRNumber { get; set; }
        public string FSValidation { get; set; }
        public string SSValidation { get; set; }
        public string FSValidatorID { get; set; }
        public string SSValidatorID { get; set; }
        //Namel
        public async Task<DataSet> getOverride(string jou, string pay, string amount)
        {
            DataSet dejou;
            string jouid = string.Empty;
            dejou = await getfareid(jou);
            jouid = dejou.Tables[0].Rows[0]["FareId"].ToString();
            var result = await apiCall.ExecuteMaxDataDataTableFareAPI("Sp_GetMaxVeh", decimal.Parse(amount), decimal.Parse(jouid));
            DataSet ds = result.Data;
            return ds;
        }

        public async Task<DataSet> getfareid(string jou)
        {
            string query = string.Empty;
            query = "select * from MasterJourneyFare where ShortDesc='" + jou + "'";
            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;
        }
        public async Task<DataSet> FormDetails(string date, string shift, string lane, string Payment, string Journey, string TC, string operatorclass, string AVC, string filter, string TransactionID, string VehNumber, string FromDate, string ToDate, string Bank_Id, string TagID)
        {
            string query = string.Empty;
            string shiftfinal = string.Empty;
            string lanefinal = string.Empty;
            string paymentfinal = string.Empty;
            string journeyfinal = string.Empty;
            string tcfinal = string.Empty;
            string operatorfinal = string.Empty;
            string avcfinal = string.Empty;
            string final_date = string.Empty;
            string SearchDate = string.Empty;
            string paymentTowed = string.Empty;
            string FilterData = string.Empty;

            shiftfinal = shift == "0" ? "" : " and Shift =" + shift;
            lanefinal = lane == "All" ? "" : " and LaneNumber ='" + lane + "'";
            journeyfinal = Journey == "All" ? "" : " and JourneyType='" + Journey + "'";
            tcfinal = TC == "All" ? "" : " and User_id ='" + TC + "'";
            operatorfinal = operatorclass == "All" ? "" : " and Veh_type = '" + operatorclass + "'";
            avcfinal = AVC == "All" ? "" : " and AVC_Class ='" + AVC + "'";
            SearchDate = " and TDate Between '" + FromDate + "' and '" + ToDate + "'";

            query = "SELECT TransactionID,Veh_type,Bank_VClass,AVC_Class,LaneNumber,User_id,case when shift=1 then 'SHIFT A' when shift=2 then 'SHIFT B' when shift=3 then 'SHIFT C' else CONVERT(varchar(10), shift) end as Shift,TDate,TTime,MethodOfPay,JourneyType,VehicleNumber,TCAxles,case when (MethodOfPay='ETC' and acc_amount!=0) then acc_amount else fare end as fare,OverLoadedFare,PenaltyFare,case when TransactionDescription like '%ETC-EXEMPT By Get Status%' then 'ETC-EXEMPT By Get Status' else TransactionDescription end TransactionDescription, TagID,OverrideReason,OperationType,OverrideClass,IsDeleted,LocalTagInfo,AVCAxles,WIMweight,PermisibleWeight,case when TransactionDescription like '%ETC-EXEMPT By Get Status%' then 0 else 1 end 'TranStatus',ValidatorRemark,ANPRNumber,FSValidation, SSValidation, FSValidatorID, SSValidatorID FROM TransactionDetail where ";

            if (filter == "Reviewed Pending")
            {
                if (Payment == "All")
                {
                    paymentTowed = "((MethodOfPay in('Cash','CC','DC','Paytm','UPI','CARD') and (Veh_type !=AVC_Class or AVC_Class is null)) or (MethodOfPay in('Exempt','SC','Fleet','Violation','NSV')) or  TransactionDescription like'%Towed%' or JourneyType='ET' or JourneyType='DPRJ' or JourneyType='DP') AND ((TransactionDescription like '%ETC-EXEMPT By Get Status%'  and ISNULL(VehicleNumber, '') != ISNULL(ANPRNumber, '')) or TransactionDescription not like '%ETC-EXEMPT By Get Status%')";
                }
                else if (Payment.Contains("Towed"))
                {
                    paymentTowed = " TransactionDescription like'%Towed Vehicle%' ";
                }
                //else if (Payment.Contains('-'))
                //{
                //    string comnt = Payment;
                //    comnt = comnt.Replace("EXEMPT-", "");
                //    paymentTowed = "MethodOfPay in('Exempt') and TransactionDescription like'%" + comnt + "%' ";
                //}
                else if (Payment.Contains("-"))
                {
                    string comnt = Payment.Replace("EXEMPT-", "");
                    paymentTowed = "MethodOfPay IN ('Exempt') AND ( " +
                                   " (TransactionDescription LIKE '%ETC-EXEMPT By Get Status%' AND ISNULL(VehicleNumber, '') != ISNULL(ANPRNumber, '')) " +
                                   " OR TransactionDescription NOT LIKE '%ETC-EXEMPT By Get Status%' ) " +
                                   "AND TransactionDescription LIKE '%" + comnt + "%'";
                }
                else if (Payment == "ETC")
                {
                    query += "MethodOfPay !='ETC' AND (Veh_type !=AVC_Class or AVC_Class is null)  and (ShiftDate <= '" + date + "'" + " and ValidationFlag =0 and MalTagFlag=0 and IsDeleted=0 ) and TransactionID in(" + Environment.NewLine +
                            "SELECT TransactionID FROM TransactionDetail" + Environment.NewLine + " where " + "ShiftDate <='" + date + "'" + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal +
                             " INTERSECT " + Environment.NewLine +
                            "SELECT TransactionID FROM ETC_Transaction_Detail) order by cast(TDate as varchar)+' '+cast(TTime as varchar)";

                }
                else if (Payment == "CASH" || Payment == "CC" || Payment == "DC" || Payment == "Paytm" || Payment == "UPI")
                    paymentTowed = "(MethodOfPay in('" + Payment + "') and (Veh_type !=AVC_Class or AVC_Class is null))";

                else // running only for SC ,Fleet , Violation ,Exempt
                {
                    paymentTowed = "(MethodOfPay in('" + Payment + "'))";
                }
                if (Payment != "ETC")
                {
                    query += paymentTowed + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + " and ShiftDate <= '" + date + "'" + " and ValidationFlag =0 and MethodOfPay!='ETC' and GSValidationFlag=0 and MalTagFlag=0 and IsDeleted=0 ORDER BY TranStatus, cast(TDate as varchar)+' '+cast(TTime as varchar)";
                }
            }
            else if (filter == "Reviewed")
            {
                if (Payment == "All")
                    paymentTowed = "MethodOfPay in('Cash','CC','DC','Paytm','Exempt','SC','Fleet','Violation','ETC','UPI','NA','CARD') ";

                else if (Payment.Contains('-'))
                {
                    string comnt = Payment;
                    comnt = comnt.Replace("EXEMPT-", "");
                    paymentTowed = "MethodOfPay in('Exempt') and TransactionDescription like'%" + comnt + "%' ";
                }
                else
                {
                    paymentTowed = "MethodOfPay ='" + Payment + "'";
                }
                final_date = " and ShiftDate= '" + date + "'";
                query += paymentTowed + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + final_date + " and (( MethodOfPay='ETC' ) or (ValidationFlag =1 and  MethodOfPay !='ETC')) and MalTagFlag=0 and IsDeleted=0 order by cast(TDate as varchar)+' '+cast(TTime as varchar)";

            }
            else if (filter == "ETC Transaction Pending")
            {
                query = @"SELECT T.TransactionID,T.AVC_Class,T.LaneNumber,T.User_id,case when shift=1 then 'SHIFT A' when shift=2 then 'SHIFT B' when shift=3 then 'SHIFT C' else CONVERT(varchar(10), shift) end as Shift,T.TDate,T.TTime,T.MethodOfPay,T.JourneyType,T.LocalTagInfo,
               T.VehicleNumber,T.TCAxles,T.Acc_Amount as Fare,T.OverLoadedFare,T.PenaltyFare,T.TransactionDescription,T.TagID,T.OverrideReason,T.OperationType,
               T.OverrideClass,T.IsDeleted,t.Bank_TranId,Bank_VClass,Veh_type,AVCAxles,WIMweight,PermisibleWeight,T.ValidatorRemark,T.ANPRNumber,T.FSValidation, T.SSValidation, T.FSValidatorID, T.SSValidatorID
			    from TransactionDetail T where 
               (((Bank_VCLass= 'CarJeep' and AVC_Class !='CarJeep') or (Bank_VCLass= 'LCV' and AVC_Class not in ('CarJeep','LCV'))
                or (Bank_VCLass in('Bus2X','Truck2X') and AVC_Class not in ('CarJeep','LCV','Bus2X','Truck2X'))) 
				and T.AVC_Class not in ('Auto','CarJeep','Tractor') or(MethodOfPay='ETC' and LocalTagInfo in('LC','LP','MP')))
                 and (T.ValidationFlag=0 or T.ExemptValidation = 2) and t.MalTagFlag=0 and MethodOfPay='ETC'  and FareType!='DECLINED' and T.ShiftDate <='" + date + "'" + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + " order by cast(TDate as varchar)+' '+cast(TTime as varchar)";
            }
            else if (filter == "outerlanedata")
            {
                query = @"SELECT '' as TransactionID,avc_class as Veh_type,'' as AVC_Class,Lane_Number as  LaneNumber,'' as User_id,0 as Shift,Date as TDate,Time as TTime,'' as MethodOfPay,
                     '' as JourneyType,'' as VehicleNumber,'' as TCAxles,0 as Fare,0 as OverLoadedFare,0 as PenaltyFare, '' as TransactionDescription,
                     '' as TagID,'' as OverrideReason,'' as OperationType,'' as Bank_VClass,'' as OverrideClass,'' as IsDeleted,'' as LocalTagInfo,'' as AVCAxles,0 as WIMweight,0 as PermisibleWeight,ValidatorRemark,ANPRNumber,FSValidation, SSValidation, FSValidatorID, SSValidatorID FROM OuterlaneAVC where Date='" + date + "' ";
            }
            else if (filter == "Search")
            {
                if (TransactionID != "0")
                {
                    query += "TransactionID = '" + TransactionID + "'";

                }
                else if (Bank_Id != "0")
                {
                    query += "Bank_TranId = '" + Bank_Id + "'";
                }
                else if (TagID  != "0")
                {
                    query += "TagID = '" + TagID + "'" + SearchDate;
                }
                else
                {
                    query += "VehicleNumber like '%" + VehNumber + "%'" + SearchDate;
                }
            }

            else if (filter == "Search")
            {
                if (TransactionID == "undefined")
                {
                    query += "VehicleNumber like '%" + VehNumber + "%'" + SearchDate;
                }
                else
                {
                    query += "TransactionID = '" + TransactionID + "'";
                }

            }
            else if (filter == "OverLoad Transaction")
            {
                if (Payment == "All")
                {
                    paymentTowed = "MethodOfPay in('Cash','CC','DC','Paytm','SC','UPI')";
                }
                else
                {
                    paymentTowed = "MethodOfPay ='" + Payment + "'";
                }
                query += paymentTowed + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + " and isOverloaded=1 and ShiftDate <= '" + date + "'" + " and ValidationFlag =0 and MalTagFlag=0 and IsDeleted=0 order by cast(TDate as varchar)+' '+cast(TTime as varchar)";
            }
            else if (filter == "Cancel")
            {
                if (Payment == "All")
                {
                    paymentfinal = "(MethodOfPay in('Cash','CC','DC','Paytm','ETC','Exempt','SC','Fleet','Violation','UPI'))";
                }
                else
                {
                    paymentfinal = "MethodOfPay ='" + Payment + "'";
                }
                string cancel_date = " and TDate ='" + date + "'";
                query += paymentfinal + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + cancel_date + " and IsDeleted =1 order by cast(TDate as varchar)+' '+cast(TTime as varchar)";
            }
            else if (filter == "AVC Class NA")
            {
                query += " ShiftDate = '" + date + "'" + " and AVC_Class='NA' and MalTagFlag=0 and IsDeleted=0 ORDER BY TranStatus, CAST(TDate AS VARCHAR) + ' ' + CAST(TTime AS VARCHAR)";
            }

            else if (filter == "Local Pass Transaction")
            {
                query = @"MethodOfPay='ETC' and IsLocalValidationFlag=0 and LocalTagInfo in('LP','LC','EX','MP') and T.ShiftDate ='" + date + "'" + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + " ORDER BY CAST(TDate AS VARCHAR) + ' ' + CAST(TTime AS VARCHAR)";
            }
            else if (filter == "Get Status Transactions")
            {

                query += "MethodOfPay='Exempt' " + shiftfinal + lanefinal + journeyfinal + tcfinal + operatorfinal + avcfinal + final_date + " and MalTagFlag=0 and IsDeleted=0 and GSValidationFlag=1  and ValidationFlag=0 order by cast(TDate as varchar)+' '+cast(TTime as varchar)";
            }

            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;
        }

        public async Task<int> Update_operation(string TransactionId, string operation, string OverloadAmount, string PenaltyAmount, string Reason, string Vehiclefare, string overrideveh, string overridejou, string payment_method, string veh_Class, string Jou_Type, string userid, string avc_class, string tdate, string TC_User, string shift, string MapperClass, string vehicleno)
        {
            try
            {
                DataSet ds2;
                DataSet dsp;
                int i = 0;
                string avc_classification = string.Empty;
                string query = string.Empty;
                string query2 = string.Empty;
                string query3 = string.Empty;
                string overrideAmount = string.Empty;
                string qoverrideAmount = string.Empty;
                string qoperation = string.Empty;
                string qtranid = string.Empty;
                string qoverloadamount = string.Empty;
                string qpenaltyamount = string.Empty;
                string qreason = string.Empty;
                string qoverrideveh = string.Empty;
                string qoverridejou = string.Empty;
                string qoverridediff = string.Empty;
                string qoverridepm = string.Empty;
                string qAVC_Clsfn = string.Empty;
                string quserid = string.Empty;
                string qdate = string.Empty;
                string qtime = string.Empty;
                string qpermisibleWeight = string.Empty;
                decimal overridiff = 0;
                string todaydate = DateTime.Now.ToString("yyyy-MM-dd");
                string time = DateTime.Now.ToString("HH:mm:ss");
                gb.CreateLog($"\n");
                gb.CreateLog($"Starting operation '{operation}' for TransactionID: {TransactionId} ValidaterID:{userid}");
                if (payment_method == "Violation")
                {
                    overridejou = "SJ";
                }
                if (operation == "AVC Class Correct")
                {
                    overrideveh = avc_class;
                    overridejou = Jou_Type;
                }

                if (overrideveh == "" || overridejou == "")
                {
                    OverloadAmount = "0";
                    PenaltyAmount = "0";
                }
                else
                {
                    if (payment_method != "ETC")
                    {
                        ds2 = await getamount(overrideveh, overridejou);
                        overrideAmount = ds2.Tables[0].Rows[0]["Amount"].ToString();
                        if (Convert.ToInt32(OverloadAmount) > 0)
                            OverloadAmount = overrideAmount;

                        if (Convert.ToInt32(PenaltyAmount) > 0)
                            PenaltyAmount = overrideAmount;

                        overridiff = Convert.ToDecimal(overrideAmount) - Convert.ToDecimal(Vehiclefare);
                    }
                    else
                    {
                        ds2 = await getamount(overrideveh, overridejou);
                        overrideAmount = ds2.Tables[0].Rows[0]["Amount"].ToString();
                        overridiff = Convert.ToDecimal(overrideAmount) - Convert.ToDecimal(Vehiclefare);
                    }
                }
                if (operation != "SystemViolation" && operation != "Non Tollable Vehicle")
                {
                    if (payment_method == "Violation" || payment_method == "Fleet")
                    {
                        if (overrideveh == null || overrideveh == "" || overrideveh == "NA")
                        {
                            dsp = await GetPermisibleWeight(avc_class);
                        }
                        else
                        {
                            dsp = await GetPermisibleWeight(overrideveh);
                        }
                        qpermisibleWeight = ", PermisibleWeight = '" + dsp.Tables[0].Rows[0]["PermisibleWeight"].ToString() + "'";
                    }
                }
                if (payment_method == "ETC")
                {
                    qoverridepm = ", OverridePM ='ETC'";
                }
                else
                {
                    qoverridepm = ", OverridePM ='CASH'";
                    qoverloadamount = ", OverLoadedFare =" + OverloadAmount;
                }
                query = "update TransactionDetail set ValidationFlag = 1,ExemptValidation = 1";
                qtranid = " where TransactionID =" + TransactionId;
                qoverrideveh = ",  OverrideClass ='" + overrideveh + "'";
                qoverridejou = ", OverrideJourney ='" + overridejou + "'";
                qoverrideAmount = ", OverrideAmt =" + overrideAmount;
                qoverridediff = ", OverrideDiff =" + overridiff;
                qreason = ", OverrideReason ='" + Reason + "'";
                qoperation = ", OperationType ='" + operation + "'";
                quserid = ", Validator ='" + userid + "'";
                qdate = ", ReviewDate ='" + todaydate + "'";
                qtime = ", ReviewTime ='" + time + "'";
                if (operation == "TC Correct" || operation == "Fleet")
                {
                    qoverrideveh = ",  OverrideClass ='" + veh_Class + "'";
                    qoverrideAmount = ", OverrideAmt =" + Vehiclefare;

                    query += ", OperationType = '" + operation + "'" + qoverrideveh + qoverrideAmount + qreason + quserid + qdate + qtime + qtranid;

                    if (payment_method == "ETC")
                    {
                        DataSet ds = null;
                        ds = await GetAVCclassificatioon(veh_Class);
                        avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                        qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                        query2 = "update ETC_Transaction_Detail set Validate=1" + qAVC_Clsfn + qtranid;
                    }
                }
                if (operation == "SystemViolation")
                {
                    query += ", OperationType = '" + operation + "'" + qreason + quserid + qdate + qtime + qtranid;
                }
                if (operation == "Vehicle Run Through")
                {
                    query += ", OperationType = '" + operation + "'" + ", VehicleNumber = '" + vehicleno + "'" + qreason + qoverrideveh + quserid + qdate + qtime + qpermisibleWeight + qtranid;
                }
                else if (operation == "Operator Responsible")
                {
                    if (payment_method == "Fleet")
                    {
                        query += qpermisibleWeight;
                    }
                    else if (payment_method == "Violation")
                    {
                        query += qpermisibleWeight + ", VehicleNumber = '" + vehicleno + "'";
                    }
                   
                    query += qoverrideveh + qoverridejou + qoverrideAmount + qoverridediff + qoverridepm + qreason + quserid + qoverloadamount  + qoperation + qdate + qtime + qtranid;
                    if (payment_method == "ETC")
                    {
                        DataSet ds = null;
                        ds = await GetAVCclassificatioon(overrideveh);
                        avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                        qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                        query2 = "update ETC_Transaction_Detail set Validate=1" + ",IsViolation =1" + qtranid;
                    }
                }
                else if (operation == "Non Tollable Vehicle")
                {
                    qoverrideveh = ",  OverrideClass ='Auto'";
                    query += qoverrideveh + qreason + quserid + qoperation + qdate + qtime + qtranid;
                }

                if (operation == "Mapper Correct")
                {
                    overrideveh = MapperClass;
                    overridejou = Jou_Type;
                    qoverrideveh = ",  OverrideClass ='" + overrideveh + "'";
                    qoverrideAmount = ", OverrideAmt =" + Vehiclefare;

                    query += ", OperationType = '" + operation + "'" + qreason + qoverrideveh + qoverrideAmount + quserid + qdate + qtime + qtranid;
                    if (payment_method == "ETC")
                    {
                        DataSet ds = null;
                        ds = await GetAVCclassificatioon(veh_Class);
                        avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                        qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                        query2 = "update ETC_Transaction_Detail set Validate=1" + qtranid;
                        query3 = "update RequestPayStatus set isvalidate=1 " + qtranid;
                    }
                }
                else if (operation == "Over Ride" || operation == "Exempt Denied" || operation == "SVC Class" || operation == "Violation Denied" || operation == "Fleet Denied")
                {
                    query += qoverrideveh + qoverridejou + qoverrideAmount + qoverridediff + qoverridepm + qreason + quserid + qoverloadamount +
                              qoperation + qdate + qtime + qtranid;
                    if (payment_method == "ETC")
                    {
                        DataSet ds = null;
                        ds =await GetAVCclassificatioon(overrideveh);
                        avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                        qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                        query2 = "update ETC_Transaction_Detail set Validate=1" + ",IsViolation =1" + qtranid;
                        query3 = "update RequestPayStatus set isvalidate=1 " + qtranid;
                    }
                }

                else if (operation == "Tag Correct")
                {
                    string qetctagclass = string.Empty;
                    string vehclass = string.Empty;
                    string avcclas = string.Empty;
                    string tag = string.Empty;
                    DataSet ds = null;
                    DataSet ds1 = null;
                    ds =await GetAVCclassificatioon(overrideveh);
                    avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                    ds1 =await GetETcTagClass(overrideveh);
                    tag = ds1.Tables[0].Rows[0]["ETC_TagClass"].ToString();
                    qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                    qetctagclass = ",TagVehicleClassification=" + tag;
                    vehclass = ", Veh_type = '" + overrideveh + "'";
                    avcclas = ", AVC_Class = '" + overrideveh + "'";
                    query = "update TransactionDetail set ValidationFlag = 1,ExemptValidation = 1" + vehclass + avcclas + qoperation + qreason + quserid + qdate + qtime + qtranid;
                    query2 = "update ETC_Transaction_Detail set Validate=1" + qAVC_Clsfn + qetctagclass + qtranid;
                }
                else if (operation == "AVC Class Correct")
                {
                    query += qoverrideveh + qoverridejou + qoverrideAmount + qoverridediff + qoverridepm + qreason + quserid + qoverloadamount +
                              qoperation + qdate + qtime + qtranid;
                    if (payment_method == "ETC")
                    {
                        DataSet ds = null;
                        ds =await GetAVCclassificatioon(overrideveh);
                        avc_classification = ds.Tables[0].Rows[0]["AVC_Class"].ToString();
                        qAVC_Clsfn = ",AVCVehicleClassification=" + avc_classification;
                        query2 = "update ETC_Transaction_Detail set Validate=1" + ",IsViolation =1" + qtranid;
                        query3 = "update RequestPayStatus set isvalidate=1 " + qtranid;
                    }
                }
                if (operation == "Class Correction")
                {
                    query += ", OperationType = '" + operation + "'" + qoverrideveh + qreason + quserid + qdate + qtime + qtranid;
                    if (payment_method == "ETC")
                    {
                        query2 = "update ETC_Transaction_Detail set Validate=1" + "" + qtranid;
                        query3 = "update RequestPayStatus set isvalidate=1 " + qtranid;
                    }
                }

                else if (operation == "Save Comment")
                {
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),IsLocalValidationFlag = 1,Remark = '" + Reason + " " + "'+ convert(varchar, getdate(), 120) +'" + " " + userid + "'" + qtranid; ;
                    query2 = "update ETC_Transaction_Detail set Validate=1" + qtranid;
                }

                //else if (operation == "UpdateVehicleNo")
                //{
                //    if (Reason == "" || Reason == string.Empty)
                //    {
                //        Reason = vehicleno;
                //    }
                //    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),ExemptValidation = 2,ValidationFlag = 1 ";
                //    query += ",TransactionDescription+='" + " " + operation + " " + userid + " " + todaydate + " " + time + "' ,VehicleNumber='" + Reason + "'" + qtranid;
                //    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, Reason, userid);
                //    DataSet ds = result.Data;
                //    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                //}

                //else if (operation == "VehicleNoCorrect")
                //{
                //    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),ExemptValidation = 2,ValidationFlag = 1 ";
                //    query += ",TransactionDescription+='" + " " + operation + " " + userid + " " + todaydate + " " + time + "' " + qtranid;
                //    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, vehicleno, userid);
                //    DataSet ds = result.Data;
                //    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                //}

                //else if (operation == "UpdateVehicle")
                //{
                //    if (Reason == "" || Reason == string.Empty)
                //    {
                //        Reason = vehicleno;
                //    }
                //    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),GSValidationFlag = 1";
                //    query += ",ValidatorRemark='" + " " + operation + " " + userid + " " + todaydate + " " + time + "' ,VehicleNumber='" + Reason + "'" + qtranid;

                //}

                //else if (operation == "VehicleCorrect")
                //{
                //    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),GSValidationFlag = 1";
                //    query += ",ValidatorRemark='" + " " + operation + " " + userid + " " + todaydate + " " + time + "' " + qtranid;
                //}
                else if (operation == "UpdateVehicleNo")
                {
                    if (Reason == "" || Reason == string.Empty)
                    {
                        Reason = vehicleno;
                    }
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120), ExemptValidation = 2, ValidationFlag = 1, SSValidatorID='" + userid + "', SSValidation='" + todaydate + " " + time + "' ";
                    query += ",TransactionDescription+='" + " " + operation + "' ,VehicleNumber='" + Reason + "', SSVRN='" + Reason + "'" + qtranid;
                    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, Reason, userid);
                    DataSet ds = result.Data;
                    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    gb.CreateLog($"Vehicle updated for TransactionID: {TransactionId}, New Vehicle: {Reason}, Result: {i}");
                }

                else if (operation == "VehicleNoCorrect")
                {
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),ExemptValidation = 2,ValidationFlag = 1, SSValidatorID='" + userid + "', SSValidation='" + todaydate + " " + time + "' ";
                    query += ",TransactionDescription+='" + " " + operation + "',SSVRN='" + vehicleno + "'  " + qtranid;
                    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, vehicleno, userid);
                    DataSet ds = result.Data;
                    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    gb.CreateLog($"Vehicle correction for TransactionID: {TransactionId}, Result: {i}");
                }
                //-------- if vh No = ANPR No matched
                else if (operation == "UpdateVehicleN")
                {
                    if (Reason == "" || Reason == string.Empty)
                    {
                        Reason = vehicleno;
                    }
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120), ExemptValidation = 2, ValidationFlag = 1, FSValidatorID='" + userid + "', SSValidatorID='ANPR Validation', FSValidation='" + todaydate + " " + time + "',SSValidation='" + todaydate + " " + time + "' ";
                    query += ",TransactionDescription+='" + " " + operation + "' ,VehicleNumber='" + Reason + "',  FSVRN='" + Reason + "'" + qtranid;
                    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, Reason, userid);
                    DataSet ds = result.Data;
                    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    gb.CreateLog($"ANPR vehicle update for TransactionID: {TransactionId}, Vehicle: {Reason}");
                }

                else if (operation == "VehicleNCorrect")
                {
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),ExemptValidation = 2,ValidationFlag = 1, FSValidatorID='" + userid + "',  SSValidatorID='ANPR Validation', FSValidation='" + todaydate + " " + time + "',SSValidation='" + todaydate + " " + time + "' ";
                    query += ",TransactionDescription+='" + " " + operation + "', FSVRN='" + vehicleno + "'  " + qtranid;
                    var result = await apiCall.ExecuteQueryAPI("USP_ETCExemptionValidation", TransactionId, vehicleno, userid);
                    DataSet ds = result.Data;
                    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    gb.CreateLog($"ANPR vehicle correction for TransactionID: {TransactionId}, Result: {i}");
                }
                //-------

                else if (operation == "UpdateVehicle")
                {
                    if (Reason == "" || Reason == string.Empty)
                    {
                        Reason = vehicleno;
                    }
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),GSValidationFlag = 1, FSValidatorID='" + userid + "', FSValidation='" + todaydate + " " + time + "'";
                    query += ",ValidatorRemark='" + " " + operation + "' ,VehicleNumber='" + Reason + "', FSVRN='" + Reason + "'" + qtranid;

                    gb.CreateLog($"Vehicle update for TransactionID: {TransactionId}, Vehicle: {Reason}");
                }

                else if (operation == "VehicleCorrect")
                {
                    query = "update TransactionDetail set UpdateDateTime=convert(varchar, getdate(), 120),GSValidationFlag = 1, FSValidatorID='" + userid + "', FSValidation='" + todaydate + " " + time + "'";
                    query += ",ValidatorRemark='" + " " + operation + "', FSVRN='" + vehicleno + "'" + qtranid;
                    gb.CreateLog($"Vehicle correction for TransactionID: {TransactionId}");
                }

                else if (operation == "Remove Overload")
                {
                    var result = await apiCall.ExecuteQueryAPI("USP_RemoveOverload", TransactionId, Reason, userid);
                    DataSet ds = result.Data;
                    i = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                    gb.CreateLog($"Overload removed for TransactionID: {TransactionId}, Result: {i}");
                }

                else if (operation == "Cancel Transaction")
                {
                    var resul = await apiCall.ExecuteQueryAPI("Check_CashupForCancelTran", TransactionId);
                    DataSet ds = resul.Data;
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        bool isdeleted, validationflag;
                        query = "";
                        string qstr = "select ValidationFlag,IsDeleted from TransactionDetail where TransactionID='" + TransactionId + "'";
                        var result = await apiCall.ExecuteDataTableAPI(qstr);
                        ds = result.Data;
                        isdeleted = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsDeleted"].ToString());
                        validationflag = Convert.ToBoolean(ds.Tables[0].Rows[0]["ValidationFlag"].ToString());
                        if (isdeleted == false)
                        {
                            if (validationflag == true)
                            {
                                query = "update TransactionDetail set IsDeleted = 1,ExemptValidation = 1";
                                query += ", OperationType = '" + operation + "'" + quserid + qreason + qdate + qtime + qtranid;
                                var res = await apiCall.ExecuteSingleQueryAPI(query);
                                i = res.Data;
                                if (i > 0)
                                    i = 7;
                                else
                                    i = 0;
                            }
                            else
                                i = 6;
                        }
                        else
                            i = 5;
                    }
                    else i = 9;
                }
                if (operation != "Cancel Transaction" && operation != "Remove Overload")
                {
                    if (payment_method == "ETC")
                    {
                        var res = await apiCall.ExecuteSqlTransactionAPI(query, query2, query3);
                        i = res.Data;
                    }
                    else
                    {
                        var res = await apiCall.ExecuteSingleQueryAPI(query);
                        i = res.Data;
                    }
                }

                return i;
            }
            catch (Exception ex)
            {
                gb.CreateLog(operation + ":" + ex);
                return 0;
            }
        }

        public async Task<DataSet> getamount(string vehicleid, string journeyid)
        {
            string query = string.Empty;
            query = "select Amount from ConfigTollRate a join MasterVehicleClass mv on mv.VehicleClassId=a.VehicleClassId join MasterJourneyFare mj on mj.FareId=a.FareId where mv.ShortDesc='" + vehicleid + "' and mj.ShortDesc='" + journeyid + "' and mv.IsDeleted=0 and mj.IsDeleted=0";
            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;
        }

        public async Task<DataSet> GetAVCclassificatioon(string Vehicle_Class)
        {
            string query = string.Empty;
            query = "select AVC_Class from MasterETCMapping where AVC_ClassInWords = '" + Vehicle_Class + "'";
            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;

        }

        public async Task<DataSet> GetETcTagClass(string Vehicle_Class)
        {
            string query = string.Empty;
            query = "select MAX(ETC_TagClass) from MasterETCMapping where AVC_ClassInWords = '" + Vehicle_Class + "'";
            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;
        }
        public async Task<DataSet> GetPermisibleWeight(string VehClass)
        {
            string query = string.Empty;
            query = "select PermisibleWeight from WIMWeight where VehClass = '" + VehClass + "'";
            var result = await apiCall.ExecuteDataTableAPI(query);
            DataSet ds = result.Data;
            return ds;
        }
    }
}