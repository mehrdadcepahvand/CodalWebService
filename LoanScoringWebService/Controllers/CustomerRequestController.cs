using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Globalization;
using LoanScoringWebService.Models;

namespace LoanScoringWebService.Controllers
{
	public class CustomerRequestController : ApiController
    {
        //Example: http://localhost:4100/api/CustomerRequest/Get
        [AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpGet]
        public vwCustomer GetCustomerByCusId(string id)
        {
            using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
            {
                var a = entities.vwCustomers.FirstOrDefault(x=>x.CustomerId == id);
                return a;
            }
        }

		//Example: http://localhost:4100/api/CustomerRequest/ReadFirstRequestByCustomerId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public vwCustomerRequest GetFirstRequestByCustomerId(string id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				var a = entities.vwCustomerRequests.FirstOrDefault(x=>x.CustomerId == id);
				return a;
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetCustomerReqByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public vwCustomerRequest GetCustomerReqByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				var CustomerRequest = entities.vwCustomerRequests.FirstOrDefault(x => x.RequestId == id);
				return CustomerRequest;
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetContactByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public vwContact GetContactByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwContacts.FirstOrDefault(x => x.RequestId == id);
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetEducationsByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<vwEducation> GetEducationsByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwEducations.Where(x => x.RequestId == id).ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetJobsByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<vwJob> GetJobsByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwJobs.Where(x => x.RequestId == id).ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetOtherIncomesByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<vwOtherIncome> GetOtherIncomesByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwOtherIncomes.Where(x => x.RequestId == id).ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetLoanRecordsByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<vwLoanRecord> GetLoanRecordsByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwLoanRecords.Where(x => x.RequestId == id).ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetRequestedLoanInfoByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public vwRequestedLoanInfo GetRequestedLoanInfoByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwRequestedLoanInfoes.FirstOrDefault(x => x.RequestId == id);
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetIranianScoringByReqId
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public vwIranianScoring GetIranianScoringByReqId(long id)
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.vwIranianScorings.FirstOrDefault(x => x.RequestId == id);
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetPersonalExpense
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<PersonalExpense> GetPersonalExpense()
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.PersonalExpenses.ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetBorhanRankingLimit
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<BorhanRankingLimit> GetBorhanRankingLimit()
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.BorhanRankingLimits.ToList();
			}
		}

		//Example: http://localhost:4100/api/CustomerRequest/GetRankingAdjustmentBasis
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public List<RankingAdjustmentBasi> GetRankingAdjustmentBasis()
		{
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				return entities.RankingAdjustmentBasis.ToList();
			}
		}

		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
        ///http://localhost:4100/api/CustomerRequest/InsertIranianScoring
        public string InsertIranianScoring(List<IranianScoring> IranianScore)
        {
            string outputs = "";
            var reqId = IranianScore[0].RequestId;

            using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
            {
                try
                {
                    var ent = entities.IranianScorings.FirstOrDefault(x => x.RequestId == reqId);
                    if (ent == null)   ///////Inserting IranianScoring
					{
                        var IranianScoringEntity = new IranianScoring
						{
                            RequestId = reqId,
							CreditScore = IranianScore[0].CreditScore,
							CreditRate = IranianScore[0].CreditRate,
							ScoreCreditDate = (IranianScore[0].ScoreCreditDate != null) ? ((!IranianScore[0].ScoreCreditDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(IranianScore[0].ScoreCreditDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : IranianScore[0].ScoreCreditDate) : null,
							AdjustIncome = IranianScore[0].AdjustIncome                        
						};
                        entities.IranianScorings.Add(IranianScoringEntity);
                        entities.SaveChanges();
                        outputs = "Inserted";
                    }
                    else
                    {
                        ent.CreditScore = IranianScore[0].CreditScore;
                        ent.CreditRate = IranianScore[0].CreditRate;
                        ent.ScoreCreditDate = (IranianScore[0].ScoreCreditDate != null) ? ((!IranianScore[0].ScoreCreditDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(IranianScore[0].ScoreCreditDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : IranianScore[0].ScoreCreditDate) : null;
						ent.AdjustIncome = IranianScore[0].AdjustIncome;
						entities.SaveChanges();
						outputs = "Updated";
					}
                }
                catch (Exception ex)
                {
                    if (ex.InnerException.InnerException != null)
                        if (ex.InnerException.InnerException.Message.Contains("duplicate key"))
                            outputs = "duplicate";
                        else
                            outputs = ex.Message;
                }
            }
            return outputs;
        }

		[AllowAnonymous]
        [Authorize(Roles = "Admin, Normal")]
        [HttpPost]
		///http://localhost:4100/api/CustomerRequest/InsertCustomer
		public string InsertCustomerRegister(List<CustomerRegisterViewModel> CustomReg)
        {
            string outputs = "";
            string cusId = CustomReg[0].Customer.CustomerId;

			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
            {
                using (var transaction = entities.Database.BeginTransaction())
                {
                    try
                    {
						///////Inserting Customer
						var ent = entities.Customers.FirstOrDefault(x => x.CustomerId == cusId);
						if (ent == null)
                        {
                            var CustomerEntity = new Customer
                            {
                                CustomerId = cusId,
                                Name = CustomReg[0].Customer.Name,
                                LastName = CustomReg[0].Customer.LastName,
                                Gender = CustomReg[0].Customer.Gender,
                                BirthDate = (CustomReg[0].Customer.BirthDate != null) ? ((!CustomReg[0].Customer.BirthDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].Customer.BirthDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].Customer.BirthDate) : null,
                                CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"))
                            };
                            entities.Customers.Add(CustomerEntity);
                            entities.SaveChanges();
                        }

						//////Inserting Customer Request and getting RequestId
						var CustomerReqEntity = new CustomerRequest
                        {
                            CustomerId = cusId,
                            RequestDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")),
                            MaritalStatusTypeId = CustomReg[0].CustomerRequest.MaritalStatusTypeId,
                            ChildrenNo = CustomReg[0].CustomerRequest.ChildrenNo,
                            DependentsNo = CustomReg[0].CustomerRequest.DependentsNo,
							CellPhoneNo = CustomReg[0].CustomerRequest.CellPhoneNo,
							Email = CustomReg[0].CustomerRequest.Email
						};
                        entities.CustomerRequests.Add(CustomerReqEntity);
						entities.SaveChanges();
						long ReqId = CustomerReqEntity.RequestId;

                        ///////Inserting Contact
                        var ContactEntity = new Contact
                        {
                            RequestId = ReqId,
                            Province = CustomReg[0].Contact.Province,
                            City = CustomReg[0].Contact.City,
                            Village = CustomReg[0].Contact.Village,
                            PostCode = CustomReg[0].Contact.PostCode,
                            OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId
                        };
                        entities.Contacts.Add(ContactEntity);
						entities.SaveChanges();

						//////Inserting Education
						foreach (var edu in CustomReg[0].Education)
                        {
                            var EducationEntity = new Education
                            {
                                RequestId = ReqId,
                                DegreeTypeId = edu.DegreeTypeId,
                                FieldOfStudy = edu.FieldOfStudy,
                                University = edu.University
                            };
                            entities.Educations.Add(EducationEntity);
							entities.SaveChanges();
						}

                        //////Inserting Jobs
                        foreach (var job in CustomReg[0].Job)
                        {
                            var JobEntity = new Job
                            {
                                RequestId = ReqId,
                                JobTitleId = job.JobTitleId,
                                Income = job.Income,
                                Description = job.Description
                            };
                            entities.Jobs.Add(JobEntity);
							entities.SaveChanges();
						}

                        ///////Inserting Other Incomes
                        foreach (var other in CustomReg[0].OtherIncome)
                        {
                            var OtherEntity = new OtherIncome
                            {
                                RequestId = ReqId,
                                IncomeSource = other.IncomeSource,
                                Income = other.Income,
                                Description = other.Description
                            };
                            entities.OtherIncomes.Add(OtherEntity);
							entities.SaveChanges();
						}

                        ///////Inserting Loan Records
                        foreach (var loanRec in CustomReg[0].LoanRecord)
                        {
                            var LoanRecEntity = new LoanRecord
                            {
                                RequestId = ReqId,
                                LoanTypeId = loanRec.LoanTypeId,
                                LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null,
                                LoanAmount = loanRec.LoanAmount,
                                MonthlyInstallment = loanRec.MonthlyInstallment,
                                MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod,
                                InstallmentNo = loanRec.InstallmentNo,
                                DelayedInstallmentNo = loanRec.DelayedInstallmentNo,
                                FutureInstallmentNo = loanRec.FutureInstallmentNo
                            };
                            entities.LoanRecords.Add(LoanRecEntity);
							entities.SaveChanges();
						}

                        ////////Inserting Requested Loan Info
                        var RequestedLoanInfoEntity = new RequestedLoanInfo
                        {
                            RequestId = ReqId,
                            RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount,
                            MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity,
                            InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo
                        };
                        entities.RequestedLoanInfoes.Add(RequestedLoanInfoEntity);
                        entities.SaveChanges();

						transaction.Commit();
						outputs = "Inserted";
                    }
                    catch (Exception ex)
                    {
						transaction.Rollback();
						outputs = "error:" + ex.Message;
                    }
                }
            }            
            return outputs;
        }

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		///http://localhost:4100/api/CustomerRequest/UpdateCustomerRegister
		public string UpdateCustomerRegister(List<CustomerRegisterViewModel> CustomReg)
		{
			string outputs = "";
			string cusId = CustomReg[0].Customer.CustomerId;
			long ReqId = CustomReg[0].CustomerRequest.RequestId;

			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				using (var transaction = entities.Database.BeginTransaction())
				{
					try
					{
						///////Updating Customer
						var entCustomer = entities.Customers.FirstOrDefault(x => x.CustomerId == cusId);
						if (entCustomer != null)
						{
							entCustomer.Name = CustomReg[0].Customer.Name;
							entCustomer.LastName = CustomReg[0].Customer.LastName;
							entCustomer.Gender = CustomReg[0].Customer.Gender;
							entCustomer.BirthDate = (CustomReg[0].Customer.BirthDate != null) ? ((!CustomReg[0].Customer.BirthDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].Customer.BirthDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].Customer.BirthDate) : null;
							entCustomer.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
							entities.SaveChanges();
						}

						//////Updating Customer Request
						var entCustomerReq = entities.CustomerRequests.FirstOrDefault(x => x.RequestId == ReqId);
						if (entCustomerReq != null)
						{
							entCustomerReq.RequestDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
							entCustomerReq.MaritalStatusTypeId = CustomReg[0].CustomerRequest.MaritalStatusTypeId;
							entCustomerReq.ChildrenNo = CustomReg[0].CustomerRequest.ChildrenNo;
							entCustomerReq.DependentsNo = CustomReg[0].CustomerRequest.DependentsNo;
							entCustomerReq.CellPhoneNo = CustomReg[0].CustomerRequest.CellPhoneNo;
							entCustomerReq.Email = CustomReg[0].CustomerRequest.Email;
							entities.SaveChanges();
						}

						///////Updating Contact
						var entContact = entities.Contacts.FirstOrDefault(x => x.RequestId == ReqId);
						if (entContact != null)
						{
							entContact.Province = CustomReg[0].Contact.Province;
							entContact.City = CustomReg[0].Contact.City;
							entContact.Village = CustomReg[0].Contact.Village;
							entContact.PostCode = CustomReg[0].Contact.PostCode;
							entContact.OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId;
							entities.SaveChanges();
						}
						else
						{
							///////Inserting Contact
							var ContactEntity = new Contact
							{
								RequestId = ReqId,
								Province = CustomReg[0].Contact.Province,
								City = CustomReg[0].Contact.City,
								Village = CustomReg[0].Contact.Village,
								PostCode = CustomReg[0].Contact.PostCode,
								OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId
							};
							entities.Contacts.Add(ContactEntity);
							entities.SaveChanges();
						}

						//////Updating Education
						long educationId = 0;
						foreach (var edu in CustomReg[0].Education)
						{
							Education entEducation = new Education();

                            educationId = edu.EducationId;
							if (educationId != 0)
                            entEducation = entities.Educations.FirstOrDefault(x => x.EducationId == educationId);
							else if (educationId == 0)
                                entEducation = entities.Educations.FirstOrDefault(x => x.RequestId == ReqId);
                            
							if (entEducation != null)   /////Update
							{
								entEducation.DegreeTypeId = edu.DegreeTypeId;
								entEducation.FieldOfStudy = edu.FieldOfStudy;
								entEducation.University = edu.University;
								entities.SaveChanges();
							}
							else   ///Insert
							{
								var EducationEntity = new Education
								{
									RequestId = ReqId,
									DegreeTypeId = edu.DegreeTypeId,
									FieldOfStudy = edu.FieldOfStudy,
									University = edu.University
								};
								entities.Educations.Add(EducationEntity);
								entities.SaveChanges();
							}
						}

						//////Updating Jobs
						long jobId = 0;
						foreach (var job in CustomReg[0].Job)
						{
							jobId = job.JobId;
							var entJob = entities.Jobs.FirstOrDefault(x => x.JobId == jobId);
							if (entJob != null)   ////Update
							{
								entJob.JobTitleId = job.JobTitleId;
								entJob.Income = job.Income;
								entJob.Description = job.Description;
								entities.SaveChanges();
							}
							else   ///Insert
							{
								var JobEntity = new Job
								{
									RequestId = ReqId,
									JobTitleId = job.JobTitleId,
									Income = job.Income,
									Description = job.Description
								};
								entities.Jobs.Add(JobEntity);
								entities.SaveChanges();
							}
						}

						///////Updating Other Incomes
						long otherIncomeId = 0;
						foreach (var other in CustomReg[0].OtherIncome)
						{
							otherIncomeId = other.OtherIncomeId;
							var entOtherIncome = entities.OtherIncomes.FirstOrDefault(x => x.OtherIncomeId == otherIncomeId);
							if (entOtherIncome != null)
							{
								entOtherIncome.IncomeSource = other.IncomeSource;
								entOtherIncome.Income = other.Income;
								entOtherIncome.Description = other.Description;
								entities.SaveChanges();
							}
							else   /////Insert
							{
								var OtherEntity = new OtherIncome
								{
									RequestId = ReqId,
									IncomeSource = other.IncomeSource,
									Income = other.Income,
									Description = other.Description
								};
								entities.OtherIncomes.Add(OtherEntity);
								entities.SaveChanges();
							}
						}

						///////Updating Loan Records
						long loanRecordId = 0;
						foreach (var loanRec in CustomReg[0].LoanRecord)
						{
							loanRecordId = loanRec.LoanRecordId;
							var entLoanRecord = entities.LoanRecords.FirstOrDefault(x => x.LoanRecordId == loanRecordId);
							if (entLoanRecord != null)   /////Update
							{
								entLoanRecord.LoanTypeId = loanRec.LoanTypeId;
								entLoanRecord.LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null;
								entLoanRecord.LoanAmount = loanRec.LoanAmount;
								entLoanRecord.MonthlyInstallment = loanRec.MonthlyInstallment;
								entLoanRecord.MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod;
								entLoanRecord.InstallmentNo = loanRec.InstallmentNo;
								entLoanRecord.DelayedInstallmentNo = loanRec.DelayedInstallmentNo;
								entLoanRecord.FutureInstallmentNo = loanRec.FutureInstallmentNo;
								entities.SaveChanges();
							}
							else   ////Insert
							{
								var LoanRecEntity = new LoanRecord
								{
									RequestId = ReqId,
									LoanTypeId = loanRec.LoanTypeId,
									LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null,
									LoanAmount = loanRec.LoanAmount,
									MonthlyInstallment = loanRec.MonthlyInstallment,
									MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod,
									InstallmentNo = loanRec.InstallmentNo,
									DelayedInstallmentNo = loanRec.DelayedInstallmentNo,
									FutureInstallmentNo = loanRec.FutureInstallmentNo
								};
								entities.LoanRecords.Add(LoanRecEntity);
								entities.SaveChanges();
							}
						}

						////////Updating Requested Loan Info
						var entRequestedLoanInfo = entities.RequestedLoanInfoes.FirstOrDefault(x => x.RequestId == ReqId);
						if (entRequestedLoanInfo != null)   ///Update
						{
							entRequestedLoanInfo.RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount;
							entRequestedLoanInfo.MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity;
							entRequestedLoanInfo.InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo;
							entities.SaveChanges();
						}
						else
						{
							////////Inserting Requested Loan Info
							var RequestedLoanInfoEntity = new RequestedLoanInfo
							{
								RequestId = ReqId,
								RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount,
								MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity,
								InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo
							};
							entities.RequestedLoanInfoes.Add(RequestedLoanInfoEntity);
							entities.SaveChanges();
						}

						////////Updating Iranian Score
						var entIranian = entities.IranianScorings.FirstOrDefault(x => x.RequestId == ReqId);
						if (entIranian != null)
						{
							entIranian.CreditScore = CustomReg[0].IranianScoring.CreditScore;
							entIranian.CreditRate = CustomReg[0].IranianScoring.CreditRate;
							entIranian.ScoreCreditDate = CustomReg[0].IranianScoring.ScoreCreditDate;
							entIranian.AdjustIncome = CustomReg[0].IranianScoring.AdjustIncome;
							entities.SaveChanges();
						}
						else
						{
							var IranianScoringEntity = new IranianScoring
							{
								RequestId = ReqId,
								CreditScore = CustomReg[0].IranianScoring.CreditScore,
								CreditRate = CustomReg[0].IranianScoring.CreditRate,
								ScoreCreditDate = (!string.IsNullOrEmpty(CustomReg[0].IranianScoring.ScoreCreditDate)) ? ((!CustomReg[0].IranianScoring.ScoreCreditDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].IranianScoring.ScoreCreditDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].IranianScoring.ScoreCreditDate) : null,
								AdjustIncome = CustomReg[0].IranianScoring.AdjustIncome
							};
							entities.IranianScorings.Add(IranianScoringEntity);
							entities.SaveChanges();
						}

						transaction.Commit();
						outputs = "Updated";
					}
					catch (Exception ex)
					{
						transaction.Rollback();
						outputs = "error:" + ex.Message;
					}
				}
			}
			return outputs;
		}


		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string DestroyJobInfo(List<JobViewModel> Job)
		{
			long Id = Job[0].JobId;
			string outputs = "";
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				try
				{
					var entity = entities.Jobs.First(x => x.JobId == Id);
					//entities.Jobs.Attach(entity);
					entities.Jobs.Remove(entity);
					entities.SaveChanges();
					outputs = "Deleted";
				}
				catch (Exception ex)
				{
					outputs = ex.InnerException.InnerException.Message;
				}
			}
			return outputs;
		}

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string DestroyOtherIncome(List<OtherIncomeViewModel> OtherIncome)
		{
			long Id = OtherIncome[0].OtherIncomeId;
			string outputs = "";
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				try
				{
					var entity = entities.OtherIncomes.First(x => x.OtherIncomeId == Id);
					//entities.OtherIncomes.Attach(entity);
					entities.OtherIncomes.Remove(entity);
					entities.SaveChanges();
					outputs = "Deleted";
				}
				catch (Exception ex)
				{
					outputs = ex.InnerException.InnerException.Message;
				}
			}
			return outputs;
		}

		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpPost]
		public string DestroyLoanRecord(List<LoanRecordViewModel> LoanRecord)
		{
			long Id = LoanRecord[0].LoanRecordId;
			string outputs = "";
			using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
			{
				try
				{
					var entity = entities.LoanRecords.First(x => x.LoanRecordId == Id);
					//entities.OtherIncomes.Attach(entity);
					entities.LoanRecords.Remove(entity);
					entities.SaveChanges();
					outputs = "Deleted";
				}
				catch (Exception ex)
				{
					outputs = ex.InnerException.InnerException.Message;
				}
			}
			return outputs;
		}

	}
}
