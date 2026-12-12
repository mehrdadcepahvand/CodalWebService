using CodalWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Http;

namespace CodalWebService.Controllers
{
	public class CodalController : ApiController
    {
		//Example: http://localhost:4102/api/codal/GetAllCodalCompany
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<List<Company>> GetAllCodalCompany()
		{
			using (var entities = new BCR_CodalEntities())
			{
				return await entities.Companies
					.AsNoTracking()
					.ToListAsync();
			}
		}

		//Example: http://localhost:4102/api/codal/GetAllCodalCompanyLight
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<List<CompanyLightViewModel>> GetAllCodalCompanyLight()
		{
			using (var entities = new BCR_CodalEntities())
			{
				return await entities.Companies
					.AsNoTracking()
					.Select(x => new CompanyLightViewModel
					{
						CustomerId = x.national_code,
						LastName = x.company_name_fa
					})
					.ToListAsync();
			}
		}

		//Example: http://localhost:4102/api/codal/GetAllCodalFSVersionCodeTable
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<List<PreMappingLightViewModel>> GetAllCodalFSVersionCodeTable()
		{
			using (var entities = new BCR_CodalEntities())
			{

				return await entities.PreMappings
				.AsNoTracking()
				.Select(x => new PreMappingLightViewModel
				{
					CodeSheets = x.CodeSheets,
					CodeTables = x.CodeTables,
					SheetCodeTables = x.SheetCodeTables,
					MetaTableIdTables = x.MetaTableIdTables,
					MetaTableIdCells = x.MetaTableIdCells,
					MetaTableCodeCells = x.MetaTableCodeCells,
					Version = x.Version
				})
				.ToListAsync();
			}
		}

		//Example: http://localhost:4102/api/codal/GetCodalFSVersionByCodeTable
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<string> GetCodalFSVersionByCodeTable(int CodeTable)
		{
			using (var entities = new BCR_CodalEntities())
			{
				var preMapping = await entities.PreMappings
					.AsNoTracking()
					.FirstOrDefaultAsync(x => x.CodeTables == CodeTable);
				return preMapping?.Version;
			}
		}

		//Example: http://localhost:4102/api/codal/GetCodalCompanyLight
		[AllowAnonymous]
		[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<CompanyLightViewModel> GetCodalCompanyLight(string id)
		{
			using (var entities = new BCR_CodalEntities())
			{
				return await entities.Companies
					.AsNoTracking()
					.Where(x=>x.national_code == id)
					.Select(x => new CompanyLightViewModel
					{
						CustomerId = x.national_code,
						LastName = x.company_name_fa
					})
					.FirstOrDefaultAsync();
			}
		}

		//Example: http://localhost:4102/api/codal/GetCodalFS
		[AllowAnonymous]
		//[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<List<CodalFSLightViewModel>> GetCodalFS(int? TracingNo, string EndingTo, int? IsConsolidated, int? IsAudited, string CodalFSVersion)
		//Consolidated: 1, Audited:1
		{
			List<int?> CodesTablesList = new List<int?>();
			List<int?> MetaTableIdCellsList = new List<int?>();
			if (CodalFSVersion == "balance_sheet_01")
			{
				CodesTablesList.Add(1453);
				MetaTableIdCellsList.Add(1453);
			}
			else if (CodalFSVersion == "balance_sheet_02")
			{
				CodesTablesList.Add(899);
				MetaTableIdCellsList.AddRange(new List<int?> { 899, 917 });
			}
			else if (CodalFSVersion == "balance_sheet_03")
			{
				CodesTablesList.AddRange(new List<int?> { 899, 998 });
				MetaTableIdCellsList.AddRange(new List<int?> { 1155, 1087, 1288 });
			}
			else if (CodalFSVersion == "balance_sheet_04")
			{
				CodesTablesList.AddRange(new List<int?> { 899, 998 });
				MetaTableIdCellsList.AddRange(new List<int?> { 3370, 3237, 3223 });
			}
			////////////////////////////////////////////////////////////////////////////////////////////
			else if (CodalFSVersion == "consolidated_balance_sheet_01")
			{
				CodesTablesList.Add(929);
				MetaTableIdCellsList.Add(929);
			}
			else if (CodalFSVersion == "consolidated_balance_sheet_02")
			{
				CodesTablesList.Add(929);
				MetaTableIdCellsList.Add(1148);
			}
			else if (CodalFSVersion == "consolidated_balance_sheet_03")
			{
				CodesTablesList.Add(929);
				MetaTableIdCellsList.Add(3230);
			}
			////////////////////////////////////////////////////////////////////////////////////////////
			else if (CodalFSVersion == "PAndL_01")
			{
				CodesTablesList.Add(904);
				MetaTableIdCellsList.AddRange(new List<int?> { 904, 923 });
			}
			else if (CodalFSVersion == "PAndL_02")
			{
				CodesTablesList.AddRange(new List<int?> { 904, 1002 });
				MetaTableIdCellsList.AddRange(new List<int?> { 1084, 1152, 1285 });
			}
			else if (CodalFSVersion == "PAndL_03")
			{
				CodesTablesList.AddRange(new List<int?> { 904, 1002 });
				MetaTableIdCellsList.AddRange(new List<int?> { 3220, 3234, 3366 });
			}
			////////////////////////////////////////////////////////////////////////////////////////////
			else if (CodalFSVersion == "consolidated_PAndL_01")
			{
				CodesTablesList.Add(930);
				MetaTableIdCellsList.Add(930);
			}
			else if (CodalFSVersion == "consolidated_PAndL_02")
			{
				CodesTablesList.Add(930);
				MetaTableIdCellsList.Add(1145);
			}
			else if (CodalFSVersion == "consolidated_PAndL_03")
			{
				CodesTablesList.Add(930);
				MetaTableIdCellsList.Add(3227);
			}
			////////////////////////////////////////////////////////////////////////////////////////////
			else if (CodalFSVersion == "cashflow_01")
			{
				CodesTablesList.Add(1466);
				MetaTableIdCellsList.Add(1466);
			}
			else if (CodalFSVersion == "cashflow_02")
			{
				CodesTablesList.Add(906);
				MetaTableIdCellsList.AddRange(new List<int?> { 906, 925 });
			}
			else if (CodalFSVersion == "cashflow_03")
			{
				CodesTablesList.AddRange(new List<int?> { 1008, 906 });
				MetaTableIdCellsList.AddRange(new List<int?> { 3372, 1157, 1089, 3239, 3225, 1290 });
			}
			////////////////////////////////////////////////////////////////////////////////////////////
			else if (CodalFSVersion == "consolidated_cashflow_01")
			{
				CodesTablesList.Add(931);
				MetaTableIdCellsList.Add(931);
			}
			else if (CodalFSVersion == "consolidated_cashflow_02")
			{
				CodesTablesList.Add(931);
				MetaTableIdCellsList.Add(3232);
			}
			else if (CodalFSVersion == "consolidated_cashflow_03")
			{
				CodesTablesList.Add(931);
				MetaTableIdCellsList.Add(1150);
			}
			////////////////////////////////////////////////////////////////////////////////////////////


			using (var entities = new BCR_CodalEntities())
				{
					try
					{
						// Enforce a strict execution safety timeout just in case
						entities.Database.CommandTimeout = 180;

						if (IsConsolidated == 2)
							IsConsolidated = 1;
						else if (IsConsolidated == 1)
							IsConsolidated = 0;

						if (IsAudited == 2)
							IsAudited = 0;
						else if (IsAudited == 1)
							IsAudited = 1;

						EndingTo = DateTime.Parse(EndingTo.Replace("-", "/"), new CultureInfo("fa-IR")).ToString("yyyy-MM-dd");

						var a = await entities.CodalFS
							.AsNoTracking()
							.Where(x => x.TracingNo == TracingNo && x.EndingTo == EndingTo &&
								x.IsConsolidated == IsConsolidated && CodesTablesList.Contains(x.CodeTables) && MetaTableIdCellsList.Contains(x.MetaTableIdCells))
							.Select(x => new CodalFSLightViewModel
							{
								TracingNo = x.TracingNo,
								CodeTables = x.CodeTables,
								RowSequenceCells = x.RowSequenceCells,
								ColumnSequenceCells = x.ColumnSequenceCells,
								Value = x.Value,
								ValueNumberType = x.ValueNumberType,
								Cell = x.Cell
							})
							.ToListAsync();
						return a;
					}
					catch (Exception ex)
					{
						// Inspect ex.Message and ex.InnerException here during debug mode
						throw;
					}
				}
		}

		//Example: http://localhost:4102/api/codal/GetCodalCompanyFS
		[AllowAnonymous]
		//[Authorize(Roles = "Admin, Normal")]
		[HttpGet]
		public async Task<List<CompanyCodalFSLightViewModel>> GetCodalCompanyFS(string id)
		{
			using (var entities = new BCR_CodalEntities())
			{
				try
				{
					//entities.Database.CommandTimeout = 180; // Safeguard configuration

					//var a = await entities.vwCompanyFS
					//	.AsNoTracking()
					//	.Where(x => x.national_code == id)
					//	.Select(x => new CompanyCodalFSLightViewModel
					//	{
					//		Id = x.Id,
					//		CustomerId = x.national_code,
					//		LastName = x.CompanyName,
					//		EndingTo = x.EndingTo,
					//		IsAudited = x.IsAudited,
					//		IsConsolidated = x.IsConsolidated,
					//		CodeTables = x.CodeTables,
					//		TitleEnTables = x.TitleEnTables,
					//		TitleFaTables = x.TitleFaTables, 
					//		TracingNo = x.TracingNo
					//	})
					//	.ToListAsync();
					//return a;

					// Enforce a strict execution safety timeout just in case
					entities.Database.CommandTimeout = 180;

					// LINQ JOIN: We reconstruct the SQL View logic natively inside Entity Framework.
					// This injects the national_code filter directly into the JOIN execution tree, 
					// preventing the server from loading unwanted rows and eliminating timeouts permanently.
					//var query = "";

					var CustomerId = id.Split(',')[0];
					if (id.Split(',')[1] == "0")
					{
						//var query = from cfs in entities.CodalFS
						//			join tnc in entities.TracingNoCompanies on cfs.TracingNo equals tnc.TracingNo
						//			join comp in entities.Companies on tnc.CompanyId equals comp.Id
						//			join head in entities.headers on tnc.TracingNo equals head.tracingno

						//			// The magic line: Database index utilizes this filter immediately during the JOIN stage
						//			where comp.national_code == CustomerId  && head.symbol == tnc.Symbol

						//			select new CompanyCodalFSLightViewModel
						//			{
						//				Id = cfs.Id,
						//				CustomerId = comp.national_code, // Directly maps bigint to long? without null crashes
						//				LastName = tnc.CompanyName,
						//				Title = tnc.Title,
						//				EndingTo = cfs.EndingTo,
						//				IsAudited = cfs.IsAudited,
						//				IsConsolidated = cfs.IsConsolidated,
						//				CodeTables = cfs.CodeTables,
						//				TitleEnTables = cfs.TitleEnTables,
						//				TitleFaTables = cfs.TitleFaTables,
						//				TracingNo = cfs.TracingNo,
						//				CodeSheets = cfs.CodeSheets,
						//				SheetCodeTables = cfs.SheetCodeTable,
						//				MetaTableIdTables = cfs.MetaTableIdTables,
						//				MetaTableIdCells = cfs.MetaTableIdCells,
						//				MetaTableCodeCells = cfs.MetaTableCodeCells,
						//				SubCo = 0
						//			};

						//// Execute the structured query asynchronously against the database
						//var result = await query.AsNoTracking().ToListAsync();

						//return result;
						var query = from comp in entities.Companies
										// 1. Apply the primary filter on the smallest and most specific table first
									where comp.national_code == CustomerId

									// 2. Join with the intermediate company-tracking table
									join tnc in entities.TracingNoCompanies
										on comp.Id equals tnc.CompanyId

									// 3. Join with headers using composite keys (TracingNo and Symbol)
									join head in entities.headers
										on new { TracingNo = tnc.TracingNo, Symbol = tnc.Symbol }
										equals new { TracingNo = head.tracingno, Symbol = head.symbol }

										// 4. Finally, join with the large financial statements table
									join cfs in entities.CodalFS
										on tnc.TracingNo equals cfs.TracingNo

									select new CompanyCodalFSLightViewModel
									{
										Id = cfs.Id,
										CustomerId = comp.national_code,
										LastName = tnc.CompanyName,
										Title = tnc.Title,
										EndingTo = cfs.EndingTo,
										IsAudited = cfs.IsAudited,
										IsConsolidated = cfs.IsConsolidated,
										CodeTables = cfs.CodeTables,
										TitleEnTables = cfs.TitleEnTables,
										TitleFaTables = cfs.TitleFaTables,
										TracingNo = cfs.TracingNo,
										CodeSheets = cfs.CodeSheets,
										SheetCodeTables = cfs.SheetCodeTable,
										MetaTableIdTables = cfs.MetaTableIdTables,
										MetaTableIdCells = cfs.MetaTableIdCells,
										MetaTableCodeCells = cfs.MetaTableCodeCells,
										SubCo = 0
									};

						// Execute the query without change tracking in memory for maximum speed
						var result = await query
							.AsNoTracking()
							.ToListAsync();

						return result;

					}
					else
					{
						var query = from cfs in entities.CodalFS
									join tnc in entities.TracingNoCompanies on cfs.TracingNo equals tnc.TracingNo
									join comp in entities.Companies on tnc.CompanyId equals comp.Id
									join head in entities.headers on tnc.TracingNo equals head.tracingno

									// The magic line: Database index utilizes this filter immediately during the JOIN stage
									where comp.national_code == CustomerId

									select new CompanyCodalFSLightViewModel
									{
										Id = cfs.Id,
										CustomerId = comp.national_code, // Directly maps bigint to long? without null crashes
										LastName = tnc.CompanyName,
										Title = tnc.Title,
										EndingTo = cfs.EndingTo,
										IsAudited = cfs.IsAudited,
										IsConsolidated = cfs.IsConsolidated,
										CodeTables = cfs.CodeTables,
										TitleEnTables = cfs.TitleEnTables,
										TitleFaTables = cfs.TitleFaTables,
										TracingNo = cfs.TracingNo,
										CodeSheets = cfs.CodeSheets,
										SheetCodeTables = cfs.SheetCodeTable,
										MetaTableIdTables = cfs.MetaTableIdTables,
										MetaTableIdCells = cfs.MetaTableIdCells,
										MetaTableCodeCells = cfs.MetaTableCodeCells,
										SubCo = 1
									};

						// Execute the structured query asynchronously against the database
						var result = await query.AsNoTracking().ToListAsync();

						return result;
					}

				}
				catch (Exception ex)
				{
					// Inspect ex.Message and ex.InnerException here during debug mode
					throw;
				}
			}
		}

		//[AllowAnonymous]
		//      [Authorize(Roles = "Admin, Normal")]
		//      [HttpPost]
		/////http://localhost:4100/api/CustomerRequest/InsertCustomer
		//public string InsertCustomerRegister(List<CustomerRegisterViewModel> CustomReg)
		//      {
		//          string outputs = "";
		//          string cusId = CustomReg[0].Customer.CustomerId;

		//	using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
		//          {
		//              using (var transaction = entities.Database.BeginTransaction())
		//              {
		//                  try
		//                  {
		//				///////Inserting Customer
		//				var ent = entities.Customers.FirstOrDefault(x => x.CustomerId == cusId);
		//				if (ent == null)
		//                      {
		//                          var CustomerEntity = new Customer
		//                          {
		//                              CustomerId = cusId,
		//                              Name = CustomReg[0].Customer.Name,
		//                              LastName = CustomReg[0].Customer.LastName,
		//                              Gender = CustomReg[0].Customer.Gender,
		//                              BirthDate = (CustomReg[0].Customer.BirthDate != null) ? ((!CustomReg[0].Customer.BirthDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].Customer.BirthDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].Customer.BirthDate) : null,
		//                              CreationDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"))
		//                          };
		//                          entities.Customers.Add(CustomerEntity);
		//                          entities.SaveChanges();
		//                      }

		//				//////Inserting Customer Request and getting RequestId
		//				var CustomerReqEntity = new CustomerRequest
		//                      {
		//                          CustomerId = cusId,
		//                          RequestDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")),
		//                          MaritalStatusTypeId = CustomReg[0].CustomerRequest.MaritalStatusTypeId,
		//                          ChildrenNo = CustomReg[0].CustomerRequest.ChildrenNo,
		//                          DependentsNo = CustomReg[0].CustomerRequest.DependentsNo,
		//					CellPhoneNo = CustomReg[0].CustomerRequest.CellPhoneNo,
		//					Email = CustomReg[0].CustomerRequest.Email
		//				};
		//                      entities.CustomerRequests.Add(CustomerReqEntity);
		//				entities.SaveChanges();
		//				long ReqId = CustomerReqEntity.RequestId;

		//                      ///////Inserting Contact
		//                      var ContactEntity = new Contact
		//                      {
		//                          RequestId = ReqId,
		//                          Province = CustomReg[0].Contact.Province,
		//                          City = CustomReg[0].Contact.City,
		//                          Village = CustomReg[0].Contact.Village,
		//                          PostCode = CustomReg[0].Contact.PostCode,
		//                          OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId
		//                      };
		//                      entities.Contacts.Add(ContactEntity);
		//				entities.SaveChanges();

		//				//////Inserting Education
		//				foreach (var edu in CustomReg[0].Education)
		//                      {
		//                          var EducationEntity = new Education
		//                          {
		//                              RequestId = ReqId,
		//                              DegreeTypeId = edu.DegreeTypeId,
		//                              FieldOfStudy = edu.FieldOfStudy,
		//                              University = edu.University
		//                          };
		//                          entities.Educations.Add(EducationEntity);
		//					entities.SaveChanges();
		//				}

		//                      //////Inserting Jobs
		//                      foreach (var job in CustomReg[0].Job)
		//                      {
		//                          var JobEntity = new Job
		//                          {
		//                              RequestId = ReqId,
		//                              JobTitleId = job.JobTitleId,
		//                              Income = job.Income,
		//                              Description = job.Description
		//                          };
		//                          entities.Jobs.Add(JobEntity);
		//					entities.SaveChanges();
		//				}

		//                      ///////Inserting Other Incomes
		//                      foreach (var other in CustomReg[0].OtherIncome)
		//                      {
		//                          var OtherEntity = new OtherIncome
		//                          {
		//                              RequestId = ReqId,
		//                              IncomeSource = other.IncomeSource,
		//                              Income = other.Income,
		//                              Description = other.Description
		//                          };
		//                          entities.OtherIncomes.Add(OtherEntity);
		//					entities.SaveChanges();
		//				}

		//                      ///////Inserting Loan Records
		//                      foreach (var loanRec in CustomReg[0].LoanRecord)
		//                      {
		//                          var LoanRecEntity = new LoanRecord
		//                          {
		//                              RequestId = ReqId,
		//                              LoanTypeId = loanRec.LoanTypeId,
		//                              LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null,
		//                              LoanAmount = loanRec.LoanAmount,
		//                              MonthlyInstallment = loanRec.MonthlyInstallment,
		//                              MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod,
		//                              InstallmentNo = loanRec.InstallmentNo,
		//                              DelayedInstallmentNo = loanRec.DelayedInstallmentNo,
		//                              FutureInstallmentNo = loanRec.FutureInstallmentNo
		//                          };
		//                          entities.LoanRecords.Add(LoanRecEntity);
		//					entities.SaveChanges();
		//				}

		//                      ////////Inserting Requested Loan Info
		//                      var RequestedLoanInfoEntity = new RequestedLoanInfo
		//                      {
		//                          RequestId = ReqId,
		//                          RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount,
		//                          MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity,
		//                          InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo
		//                      };
		//                      entities.RequestedLoanInfoes.Add(RequestedLoanInfoEntity);
		//                      entities.SaveChanges();

		//				transaction.Commit();
		//				outputs = "Inserted";
		//                  }
		//                  catch (Exception ex)
		//                  {
		//				transaction.Rollback();
		//				outputs = "error:" + ex.Message;
		//                  }
		//              }
		//          }            
		//          return outputs;
		//      }

		//[AllowAnonymous]
		//[Authorize(Roles = "Admin, Normal")]
		//[HttpPost]
		/////http://localhost:4100/api/CustomerRequest/UpdateCustomerRegister
		//public string UpdateCustomerRegister(List<CustomerRegisterViewModel> CustomReg)
		//{
		//	string outputs = "";
		//	string cusId = CustomReg[0].Customer.CustomerId;
		//	long ReqId = CustomReg[0].CustomerRequest.RequestId;

		//	using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
		//	{
		//		using (var transaction = entities.Database.BeginTransaction())
		//		{
		//			try
		//			{
		//				///////Updating Customer
		//				var entCustomer = entities.Customers.FirstOrDefault(x => x.CustomerId == cusId);
		//				if (entCustomer != null)
		//				{
		//					entCustomer.Name = CustomReg[0].Customer.Name;
		//					entCustomer.LastName = CustomReg[0].Customer.LastName;
		//					entCustomer.Gender = CustomReg[0].Customer.Gender;
		//					entCustomer.BirthDate = (CustomReg[0].Customer.BirthDate != null) ? ((!CustomReg[0].Customer.BirthDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].Customer.BirthDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].Customer.BirthDate) : null;
		//					entCustomer.ChangeDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
		//					entities.SaveChanges();
		//				}

		//				//////Updating Customer Request
		//				var entCustomerReq = entities.CustomerRequests.FirstOrDefault(x => x.RequestId == ReqId);
		//				if (entCustomerReq != null)
		//				{
		//					entCustomerReq.RequestDate = DateTime.Now.ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR"));
		//					entCustomerReq.MaritalStatusTypeId = CustomReg[0].CustomerRequest.MaritalStatusTypeId;
		//					entCustomerReq.ChildrenNo = CustomReg[0].CustomerRequest.ChildrenNo;
		//					entCustomerReq.DependentsNo = CustomReg[0].CustomerRequest.DependentsNo;
		//					entCustomerReq.CellPhoneNo = CustomReg[0].CustomerRequest.CellPhoneNo;
		//					entCustomerReq.Email = CustomReg[0].CustomerRequest.Email;
		//					entities.SaveChanges();
		//				}

		//				///////Updating Contact
		//				var entContact = entities.Contacts.FirstOrDefault(x => x.RequestId == ReqId);
		//				if (entContact != null)
		//				{
		//					entContact.Province = CustomReg[0].Contact.Province;
		//					entContact.City = CustomReg[0].Contact.City;
		//					entContact.Village = CustomReg[0].Contact.Village;
		//					entContact.PostCode = CustomReg[0].Contact.PostCode;
		//					entContact.OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId;
		//					entities.SaveChanges();
		//				}
		//				else
		//				{
		//					///////Inserting Contact
		//					var ContactEntity = new Contact
		//					{
		//						RequestId = ReqId,
		//						Province = CustomReg[0].Contact.Province,
		//						City = CustomReg[0].Contact.City,
		//						Village = CustomReg[0].Contact.Village,
		//						PostCode = CustomReg[0].Contact.PostCode,
		//						OwnershipTypeId = CustomReg[0].Contact.OwnershipTypeId
		//					};
		//					entities.Contacts.Add(ContactEntity);
		//					entities.SaveChanges();
		//				}

		//				//////Updating Education
		//				long educationId = 0;
		//				foreach (var edu in CustomReg[0].Education)
		//				{
		//					Education entEducation = new Education();

		//                          educationId = edu.EducationId;
		//					if (educationId != 0)
		//                          entEducation = entities.Educations.FirstOrDefault(x => x.EducationId == educationId);
		//					else if (educationId == 0)
		//                              entEducation = entities.Educations.FirstOrDefault(x => x.RequestId == ReqId);

		//					if (entEducation != null)   /////Update
		//					{
		//						entEducation.DegreeTypeId = edu.DegreeTypeId;
		//						entEducation.FieldOfStudy = edu.FieldOfStudy;
		//						entEducation.University = edu.University;
		//						entities.SaveChanges();
		//					}
		//					else   ///Insert
		//					{
		//						var EducationEntity = new Education
		//						{
		//							RequestId = ReqId,
		//							DegreeTypeId = edu.DegreeTypeId,
		//							FieldOfStudy = edu.FieldOfStudy,
		//							University = edu.University
		//						};
		//						entities.Educations.Add(EducationEntity);
		//						entities.SaveChanges();
		//					}
		//				}

		//				//////Updating Jobs
		//				long jobId = 0;
		//				foreach (var job in CustomReg[0].Job)
		//				{
		//					jobId = job.JobId;
		//					var entJob = entities.Jobs.FirstOrDefault(x => x.JobId == jobId);
		//					if (entJob != null)   ////Update
		//					{
		//						entJob.JobTitleId = job.JobTitleId;
		//						entJob.Income = job.Income;
		//						entJob.Description = job.Description;
		//						entities.SaveChanges();
		//					}
		//					else   ///Insert
		//					{
		//						var JobEntity = new Job
		//						{
		//							RequestId = ReqId,
		//							JobTitleId = job.JobTitleId,
		//							Income = job.Income,
		//							Description = job.Description
		//						};
		//						entities.Jobs.Add(JobEntity);
		//						entities.SaveChanges();
		//					}
		//				}

		//				///////Updating Other Incomes
		//				long otherIncomeId = 0;
		//				foreach (var other in CustomReg[0].OtherIncome)
		//				{
		//					otherIncomeId = other.OtherIncomeId;
		//					var entOtherIncome = entities.OtherIncomes.FirstOrDefault(x => x.OtherIncomeId == otherIncomeId);
		//					if (entOtherIncome != null)
		//					{
		//						entOtherIncome.IncomeSource = other.IncomeSource;
		//						entOtherIncome.Income = other.Income;
		//						entOtherIncome.Description = other.Description;
		//						entities.SaveChanges();
		//					}
		//					else   /////Insert
		//					{
		//						var OtherEntity = new OtherIncome
		//						{
		//							RequestId = ReqId,
		//							IncomeSource = other.IncomeSource,
		//							Income = other.Income,
		//							Description = other.Description
		//						};
		//						entities.OtherIncomes.Add(OtherEntity);
		//						entities.SaveChanges();
		//					}
		//				}

		//				///////Updating Loan Records
		//				long loanRecordId = 0;
		//				foreach (var loanRec in CustomReg[0].LoanRecord)
		//				{
		//					loanRecordId = loanRec.LoanRecordId;
		//					var entLoanRecord = entities.LoanRecords.FirstOrDefault(x => x.LoanRecordId == loanRecordId);
		//					if (entLoanRecord != null)   /////Update
		//					{
		//						entLoanRecord.LoanTypeId = loanRec.LoanTypeId;
		//						entLoanRecord.LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null;
		//						entLoanRecord.LoanAmount = loanRec.LoanAmount;
		//						entLoanRecord.MonthlyInstallment = loanRec.MonthlyInstallment;
		//						entLoanRecord.MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod;
		//						entLoanRecord.InstallmentNo = loanRec.InstallmentNo;
		//						entLoanRecord.DelayedInstallmentNo = loanRec.DelayedInstallmentNo;
		//						entLoanRecord.FutureInstallmentNo = loanRec.FutureInstallmentNo;
		//						entities.SaveChanges();
		//					}
		//					else   ////Insert
		//					{
		//						var LoanRecEntity = new LoanRecord
		//						{
		//							RequestId = ReqId,
		//							LoanTypeId = loanRec.LoanTypeId,
		//							LoanDate = (loanRec.LoanDate != null) ? ((!loanRec.LoanDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(loanRec.LoanDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : loanRec.LoanDate) : null,
		//							LoanAmount = loanRec.LoanAmount,
		//							MonthlyInstallment = loanRec.MonthlyInstallment,
		//							MonthlyInstallmentPeriod = loanRec.MonthlyInstallmentPeriod,
		//							InstallmentNo = loanRec.InstallmentNo,
		//							DelayedInstallmentNo = loanRec.DelayedInstallmentNo,
		//							FutureInstallmentNo = loanRec.FutureInstallmentNo
		//						};
		//						entities.LoanRecords.Add(LoanRecEntity);
		//						entities.SaveChanges();
		//					}
		//				}

		//				////////Updating Requested Loan Info
		//				var entRequestedLoanInfo = entities.RequestedLoanInfoes.FirstOrDefault(x => x.RequestId == ReqId);
		//				if (entRequestedLoanInfo != null)   ///Update
		//				{
		//					entRequestedLoanInfo.RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount;
		//					entRequestedLoanInfo.MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity;
		//					entRequestedLoanInfo.InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo;
		//					entities.SaveChanges();
		//				}
		//				else
		//				{
		//					////////Inserting Requested Loan Info
		//					var RequestedLoanInfoEntity = new RequestedLoanInfo
		//					{
		//						RequestId = ReqId,
		//						RequestedLoanAmount = CustomReg[0].RequestedLoanInfo.RequestedLoanAmount,
		//						MaxMonthlyNewRepayCapacity = CustomReg[0].RequestedLoanInfo.MaxMonthlyNewRepayCapacity,
		//						InstallmentNo = CustomReg[0].RequestedLoanInfo.InstallmentNo
		//					};
		//					entities.RequestedLoanInfoes.Add(RequestedLoanInfoEntity);
		//					entities.SaveChanges();
		//				}

		//				////////Updating Iranian Score
		//				var entIranian = entities.IranianScorings.FirstOrDefault(x => x.RequestId == ReqId);
		//				if (entIranian != null)
		//				{
		//					entIranian.CreditScore = CustomReg[0].IranianScoring.CreditScore;
		//					entIranian.CreditRate = CustomReg[0].IranianScoring.CreditRate;
		//					entIranian.ScoreCreditDate = CustomReg[0].IranianScoring.ScoreCreditDate;
		//					entIranian.AdjustIncome = CustomReg[0].IranianScoring.AdjustIncome;
		//					entities.SaveChanges();
		//				}
		//				else
		//				{
		//					var IranianScoringEntity = new IranianScoring
		//					{
		//						RequestId = ReqId,
		//						CreditScore = CustomReg[0].IranianScoring.CreditScore,
		//						CreditRate = CustomReg[0].IranianScoring.CreditRate,
		//						ScoreCreditDate = (!string.IsNullOrEmpty(CustomReg[0].IranianScoring.ScoreCreditDate)) ? ((!CustomReg[0].IranianScoring.ScoreCreditDate.Contains("/")) ? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(CustomReg[0].IranianScoring.ScoreCreditDate)).ToLocalTime().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")) : CustomReg[0].IranianScoring.ScoreCreditDate) : null,
		//						AdjustIncome = CustomReg[0].IranianScoring.AdjustIncome
		//					};
		//					entities.IranianScorings.Add(IranianScoringEntity);
		//					entities.SaveChanges();
		//				}

		//				transaction.Commit();
		//				outputs = "Updated";
		//			}
		//			catch (Exception ex)
		//			{
		//				transaction.Rollback();
		//				outputs = "error:" + ex.Message;
		//			}
		//		}
		//	}
		//	return outputs;
		//}


		//[AllowAnonymous]
		//[Authorize(Roles = "Admin, Normal")]
		//[HttpPost]
		//public string DestroyJobInfo(List<JobViewModel> Job)
		//{
		//	long Id = Job[0].JobId;
		//	string outputs = "";
		//	using (BCR_LoanScoringEnt entities = new BCR_LoanScoringEnt())
		//	{
		//		try
		//		{
		//			var entity = entities.Jobs.First(x => x.JobId == Id);
		//			//entities.Jobs.Attach(entity);
		//			entities.Jobs.Remove(entity);
		//			entities.SaveChanges();
		//			outputs = "Deleted";
		//		}
		//		catch (Exception ex)
		//		{
		//			outputs = ex.InnerException.InnerException.Message;
		//		}
		//	}
		//	return outputs;
		//}
	}
}
