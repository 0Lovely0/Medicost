using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicostReact.Server.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize]
    public class AdminController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public AdminController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        #region Dashboard

        [HttpGet("admindashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var data = await _roleService.GetDashboardAsync();

            return Ok(new
            {
                success = true,
                data
            });
        }

        #endregion

        #region Role APIs

        [HttpPost("role/create")]
        public async Task<IActionResult> CreateRole([FromBody] RoleRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RoleName))
                return BadRequest(new { success = false, message = "Role name is required" });

            request.RoleSession = Guid.NewGuid().ToString();
            request.RoleStatus = "1";

            var result = await _roleService.CreateRoleAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create role" });

            return Ok(new { success = true, message = "Role created successfully" });
        }

        [HttpPut("role/update")]
        public async Task<IActionResult> UpdateRole([FromBody] RoleRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RoleId))
                return BadRequest(new { success = false, message = "Role Id is required" });

            if (string.IsNullOrWhiteSpace(request.RoleName))
                return BadRequest(new { success = false, message = "Role name is required" });

            var result = await _roleService.UpdateRoleAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update role" });

            return Ok(new { success = true, message = "Role updated successfully" });
        }

        [HttpDelete("role/delete/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Invalid Role Id" });

            var result = await _roleService.DeleteRoleAsync(id.ToString());

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete role" });

            return Ok(new { success = true, message = "Role deleted successfully" });
        }

        [HttpGet("role/list")]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _roleService.GetRolesAsync();

            return Ok(new { success = true, data = result });
        }
        [HttpGet("pages")]
        public async Task<IActionResult> GetPages()
        {
            var result = await _roleService.GetPagesAsync();

            return Ok(new
            {
                success = true,
                data = result
            });
        }
        #endregion

        #region Client APIs

        [HttpPost("client/create")]
        public async Task<IActionResult> CreateClient([FromBody] ClientRequestDto request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request" });

            if (await _roleService.EmailExistsAsync(request.Email!))
                return BadRequest(new { success = false, message = "Email already exists" });

            if (await _roleService.MobileExistsAsync(request.Mobile!))
                return BadRequest(new { success = false, message = "Mobile already exists" });

            var result = await _roleService.CreateClientAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create client" });

            return Ok(new { success = true, message = "Client created successfully" });
        }

        [HttpPut("client/update")]
        public async Task<IActionResult> UpdateClient([FromBody] ClientRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.ClientId))
                return BadRequest(new { success = false, message = "Client Id is required" });

            var result = await _roleService.UpdateClientAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update client" });

            return Ok(new { success = true, message = "Client updated successfully" });
        }

        [HttpDelete("client/delete/{id}")]
        public async Task<IActionResult> DeleteClient(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { success = false, message = "Client Id is required" });

            var result = await _roleService.DeleteClientAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete client" });

            return Ok(new { success = true, message = "Client deleted successfully" });
        }

        [HttpGet("client/list")]
        public async Task<IActionResult> GetClients()
        {
            var result = await _roleService.GetClientsAsync();

            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Service Category APIs

        [HttpPost("service-category/create")]
        public async Task<IActionResult> CreateServiceCategory([FromBody] ServiceCategoryRequestDto request)
        {
            var result = await _roleService.CreateServiceCategoryAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create service category" });

            return Ok(new { success = true, message = "Service category created successfully" });
        }

        [HttpPut("service-category/update")]
        public async Task<IActionResult> UpdateServiceCategory([FromBody] ServiceCategoryRequestDto request)
        {
            var result = await _roleService.UpdateServiceCategoryAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update service category" });

            return Ok(new { success = true, message = "Service category updated successfully" });
        }

        [HttpDelete("service-category/delete/{id}")]
        public async Task<IActionResult> DeleteServiceCategory(string id)
        {
            var result = await _roleService.DeleteServiceCategoryAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete service category" });

            return Ok(new { success = true, message = "Service category deleted successfully" });
        }

        [HttpGet("service-category/list")]
        public async Task<IActionResult> GetServiceCategories()
        {
            var result = await _roleService.GetServiceCategoriesAsync();

            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Service APIs

        [HttpPost("service/create")]
        public async Task<IActionResult> CreateService([FromBody] ServiceRequestDto request)
        {
            var result = await _roleService.CreateServiceAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create service" });

            return Ok(new { success = true, message = "Service created successfully" });
        }

        [HttpPut("service/update")]
        public async Task<IActionResult> UpdateService([FromBody] ServiceRequestDto request)
        {
            var result = await _roleService.UpdateServiceAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update service" });

            return Ok(new { success = true, message = "Service updated successfully" });
        }

        [HttpDelete("service/delete/{id}")]
        public async Task<IActionResult> DeleteService(string id)
        {
            var result = await _roleService.DeleteServiceAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete service" });

            return Ok(new { success = true, message = "Service deleted successfully" });
        }

        [HttpGet("service/list")]
        public async Task<IActionResult> GetServices()
        {
            var result = await _roleService.GetServicesAsync();

            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Client Service APIs

        [HttpPost("client-service/create")]
        public async Task<IActionResult> CreateClientService([FromBody] ClientServiceRequestDto request)
        {
            var result = await _roleService.CreateClientServiceAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create client service" });

            return Ok(new { success = true, message = "Client service created successfully" });
        }

        [HttpPut("client-service/update")]
        public async Task<IActionResult> UpdateClientService([FromBody] ClientServiceRequestDto request)
        {
            var result = await _roleService.UpdateClientServiceAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update client service" });

            return Ok(new { success = true, message = "Client service updated successfully" });
        }

        [HttpDelete("client-service/delete/{id}")]
        public async Task<IActionResult> DeleteClientService(string id)
        {
            var result = await _roleService.DeleteClientServiceAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete client service" });

            return Ok(new { success = true, message = "Client service deleted successfully" });
        }

        [HttpGet("client-service/list")]
        public async Task<IActionResult> GetClientServices()
        {
            var result = await _roleService.GetClientServicesAsync();

            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Package APIs

        [HttpPost("package/create")]
        public async Task<IActionResult> CreatePackage([FromBody] PackageRequestDto request)
        {
            var result = await _roleService.CreatePackageAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create package" });

            return Ok(new { success = true, message = "Package created successfully" });
        }

        [HttpPut("package/update")]
        public async Task<IActionResult> UpdatePackage([FromBody] PackageRequestDto request)
        {
            var result = await _roleService.UpdatePackageAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update package" });

            return Ok(new { success = true, message = "Package updated successfully" });
        }

        [HttpDelete("package/delete/{id}")]
        public async Task<IActionResult> DeletePackage(string id)
        {
            var result = await _roleService.DeletePackageAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete package" });

            return Ok(new { success = true, message = "Package deleted successfully" });
        }

        [HttpGet("package/list")]
        public async Task<IActionResult> GetPackages()
        {
            var data = await _roleService.GetPackagesAsync();

            return Ok(new { success = true, message = "Packages fetched successfully", data });
        }

        #endregion

        #region Inquiry APIs

        [HttpGet("inquiry/{inquiryId}")]
        public async Task<IActionResult> GetInquiryById(int inquiryId)
        {
            var data = await _roleService.GetInquiryByIdAsync(inquiryId);

            if (data == null)
                return NotFound(new { success = false, message = "Inquiry not found" });

            return Ok(new { success = true, data });
        }

        [HttpGet("inquiry/client/{clientId}")]
        public async Task<IActionResult> GetInquiriesByClientId(int clientId)
        {
            var data = await _roleService.GetInquiriesByClientIdAsync(clientId);

            return Ok(new { success = true, data });
        }

        [HttpPost("inquiry/create")]
        public async Task<IActionResult> CreateInquiry([FromBody] InquiryRequestDto request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request" });

            var result = await _roleService.CreateInquiryAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create inquiry" });

            return Ok(new { success = true, message = "Inquiry created successfully" });
        }

        [HttpGet("inquiry/list")]
        public async Task<IActionResult> GetInquiries()
        {
            var data = await _roleService.GetInquiriesAsync();

            return Ok(new { success = true, data });
        }

        [HttpPut("inquiry/status")]
        public async Task<IActionResult> UpdateInquiryStatus(int inquiryId, int status)
        {
            var result = await _roleService.UpdateInquiryStatusAsync(inquiryId, status);

            return Ok(new { success = result });
        }

        #endregion

        #region Lead APIs

        [HttpGet("lead/{leadId}")]
        public async Task<IActionResult> GetLeadById(int leadId)
        {
            var data = await _roleService.GetLeadByIdAsync(leadId);

            if (data == null)
                return NotFound(new { success = false, message = "Lead not found" });

            return Ok(new { success = true, data });
        }

        [HttpGet("lead/hospital/{hospitalId}")]
        public async Task<IActionResult> GetLeadsByHospital(int hospitalId)
        {
            var data = await _roleService.GetLeadsByHospitalAsync(hospitalId);

            return Ok(new { success = true, data });
        }

        [HttpGet("lead/status/{status}")]
        public async Task<IActionResult> GetLeadsByStatus(int status)
        {
            var data = await _roleService.GetLeadsByStatusAsync(status);

            return Ok(new { success = true, data });
        }

        [HttpPost("lead/create")]
        public async Task<IActionResult> CreateLead([FromBody] LeadRequestDto request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request" });

            var result = await _roleService.CreateLeadAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create lead" });

            return Ok(new { success = true, message = "Lead created successfully" });
        }

        [HttpGet("lead/list")]
        public async Task<IActionResult> GetLeads()
        {
            var data = await _roleService.GetLeadsAsync();

            return Ok(new { success = true, data });
        }

        [HttpPut("lead/status")]
        public async Task<IActionResult> UpdateLeadStatus([FromBody] LeadRequestDto request)
        {
            var result = await _roleService.UpdateLeadStatusAsync(request.LeadId, request.Status);

            return Ok(new { success = result });
        }

        [HttpDelete("lead/delete/{leadId}")]
        public async Task<IActionResult> DeleteLead(int leadId)
        {
            if (leadId <= 0)
                return BadRequest(new { success = false, message = "Invalid Lead Id" });

            var result = await _roleService.DeleteLeadAsync(leadId);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete lead" });

            return Ok(new { success = true, message = "Lead deleted successfully" });
        }

        #endregion

        #region Estimate APIs

        [HttpGet("estimates/{estimateId}")]
        public async Task<IActionResult> GetEstimateById(int estimateId)
        {
            var data = await _roleService.GetEstimateByIdAsync(estimateId);

            if (data == null)
                return NotFound(new { success = false, message = "Estimate not found" });

            return Ok(new { success = true, data });
        }

        [HttpGet("estimates/lead/{leadId}")]
        public async Task<IActionResult> GetEstimateByLeadId(int leadId)
        {
            var data = await _roleService.GetEstimatesByLeadIdAsync(leadId);

            return Ok(new { success = true, data });
        }

        [HttpGet("estimates/status/{status}")]
        public async Task<IActionResult> GetEstimatesByStatus(int status)
        {
            var data = await _roleService.GetEstimatesByStatusAsync(status);

            return Ok(new { success = true, data });
        }

        [HttpPost("estimates")]
        public async Task<IActionResult> CreateEstimate([FromBody] EstimateRequestDto request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request" });

            var result = await _roleService.CreateEstimateAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create estimate" });

            return Ok(new { success = true, message = "Estimate created successfully" });
        }

        [HttpGet("getallestimates")]
        public async Task<IActionResult> GetEstimates()
        {
            var data = await _roleService.GetEstimatesAsync();

            return Ok(new { success = true, data });
        }

        [HttpPatch("updateestimates/status")]
        public async Task<IActionResult> UpdateEstimateStatus([FromBody] EstimateRequestDto request)
        {
            var result = await _roleService.UpdateEstimateStatusAsync(request.EstimateId, request.Status);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update estimate status" });

            return Ok(new { success = true, message = "Estimate status updated successfully" });
        }

        [HttpDelete("deleteestimates/{id}")]
        public async Task<IActionResult> DeleteEstimate(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Invalid Estimate Id" });

            var result = await _roleService.DeleteEstimateAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete estimate" });

            return Ok(new { success = true, message = "Estimate deleted successfully" });
        }

        #endregion

        #region Commission APIs

        [HttpGet("commission/lead/{leadId}")]
        public async Task<IActionResult> GetCommissionsByLeadId(int leadId)
        {
            var data = await _roleService.GetCommissionsByLeadIdAsync(leadId);

            return Ok(new { success = true, data });
        }

        [HttpGet("commission/{commissionId}")]
        public async Task<IActionResult> GetCommissionById(int commissionId)
        {
            var data = await _roleService.GetCommissionByIdAsync(commissionId);

            if (data == null)
                return NotFound(new { success = false, message = "Commission not found" });

            return Ok(new { success = true, data });
        }

        [HttpPost("commission/create")]
        public async Task<IActionResult> CreateCommission([FromBody] CommissionRequestDto request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Invalid request" });

            var result = await _roleService.CreateCommissionAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create commission" });

            return Ok(new { success = true, message = "Commission created successfully" });
        }

        [HttpGet("commission/list")]
        public async Task<IActionResult> GetCommissions()
        {
            var data = await _roleService.GetCommissionsAsync();

            return Ok(new { success = true, data });
        }

        [HttpPatch("commission/status")]
        public async Task<IActionResult> UpdateCommissionStatus([FromBody] CommissionRequestDto request)
        {
            var result = await _roleService.UpdateCommissionStatusAsync(request.CommissionId, request.Status);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update commission status" });

            return Ok(new { success = true, message = "Commission status updated successfully" });
        }

        [HttpDelete("commission/delete/{commissionId}")]
        public async Task<IActionResult> DeleteCommission(int commissionId)
        {
            if (commissionId <= 0)
                return BadRequest(new { success = false, message = "Invalid Commission Id" });

            var result = await _roleService.DeleteCommissionAsync(commissionId);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete commission" });

            return Ok(new { success = true, message = "Commission deleted successfully" });
        }

        #endregion

        #region Lead Notes

        [HttpPost("lead/note")]
        public async Task<IActionResult> CreateLeadNote([FromBody] LeadNoteRequestDto request)
        {
            var result = await _roleService.CreateLeadNoteAsync(request);

            return Ok(new { success = result, message = "Lead note added successfully" });
        }

        [HttpGet("lead/{leadId}/notes")]
        public async Task<IActionResult> GetLeadNotes(int leadId)
        {
            var data = await _roleService.GetLeadNotesAsync(leadId);

            return Ok(new { success = true, data });
        }

        [HttpDelete("lead/note/{noteId}")]
        public async Task<IActionResult> DeleteLeadNote(int noteId)
        {
            var result = await _roleService.DeleteLeadNoteAsync(noteId);

            return Ok(new { success = result, message = "Lead note deleted successfully" });
        }

        #endregion

        #region Medical Documents

        [HttpPost("medical-document/upload")]
        public async Task<IActionResult> UploadMedicalDocument([FromForm] MedicalDocumentUploadRequestDto request)
        {
            var result = await _roleService.UploadMedicalDocumentAsync(request);

            return Ok(new { success = result, message = "Medical document uploaded successfully" });
        }

        [HttpGet("medical-document/list")]
        public async Task<IActionResult> GetMedicalDocuments(int? inquiryId)
        {
            var data = await _roleService.GetMedicalDocumentsAsync(inquiryId);

            return Ok(new { success = true, data });
        }

        [HttpGet("medical-document/{documentId}")]
        public async Task<IActionResult> GetMedicalDocumentById(int documentId)
        {
            var data = await _roleService.GetMedicalDocumentByIdAsync(documentId);

            if (data == null)
                return NotFound(new { success = false, message = "Medical document not found" });

            return Ok(new { success = true, data });
        }

        [HttpPut("medical-document/review")]
        public async Task<IActionResult> ReviewMedicalDocument([FromBody] MedicalDocumentReviewRequestDto request)
        {
            var result = await _roleService.ReviewMedicalDocumentAsync(request);

            return Ok(new { success = result, message = "Medical document reviewed successfully" });
        }

        [HttpDelete("medical-document/delete/{documentId}")]
        public async Task<IActionResult> DeleteMedicalDocument(int documentId)
        {
            var result = await _roleService.DeleteMedicalDocumentAsync(documentId);

            return Ok(new { success = result, message = "Medical document deleted successfully" });
        }

        #endregion

        #region Hospital Assignment

        [HttpPost("lead/assign-hospital")]
        public async Task<IActionResult> AssignHospital([FromBody] HospitalAssignmentRequestDto request)
        {
            var result = await _roleService.AssignHospitalAsync(request);

            return Ok(new { success = result, message = "Hospital assigned successfully" });
        }

        [HttpGet("lead/hospital-assignments")]
        public async Task<IActionResult> GetHospitalAssignments(int? leadId, int? hospitalId)
        {
            var data = await _roleService.GetHospitalAssignmentsAsync(leadId, hospitalId);

            return Ok(new { success = true, data });
        }

        [HttpPut("lead/hospital-assignment")]
        public async Task<IActionResult> UpdateHospitalAssignment([FromBody] HospitalAssignmentRequestDto request)
        {
            var result = await _roleService.UpdateHospitalAssignmentAsync(request);

            return Ok(new { success = result, message = "Hospital assignment updated successfully" });
        }

        [HttpDelete("lead/hospital-assignment/{assignmentId}")]
        public async Task<IActionResult> DeleteHospitalAssignment(int assignmentId)
        {
            var result = await _roleService.DeleteHospitalAssignmentAsync(assignmentId);

            return Ok(new { success = result, message = "Hospital assignment deleted successfully" });
        }

        #endregion

        #region Procedure APIs

        [HttpPost("procedure/create")]
        public async Task<IActionResult> CreateProcedure([FromBody] ProcedureRequestDto request)
        {
            var result = await _roleService.CreateProcedureAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create procedure" });

            return Ok(new { success = true, message = "Procedure created successfully" });
        }

        [HttpPut("procedure/update")]
        public async Task<IActionResult> UpdateProcedure([FromBody] ProcedureRequestDto request)
        {
            var result = await _roleService.UpdateProcedureAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update procedure" });

            return Ok(new { success = true, message = "Procedure updated successfully" });
        }

        [HttpDelete("procedure/delete/{id}")]
        public async Task<IActionResult> DeleteProcedure(int id)
        {
            var result = await _roleService.DeleteProcedureAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete procedure" });

            return Ok(new { success = true, message = "Procedure deleted successfully" });
        }

        [HttpGet("procedure/list")]
        public async Task<IActionResult> GetProcedures()
        {
            var result = await _roleService.GetProceduresAsync();

            return Ok(new { success = true, data = result });
        }

        [HttpGet("procedure/{id}")]
        public async Task<IActionResult> GetProcedureById(int id)
        {
            var result = await _roleService.GetProcedureByIdAsync(id);

            if (result == null)
                return NotFound(new { success = false, message = "Procedure not found" });

            return Ok(new { success = true, data = result });
        }

        #endregion

        #region Procedure Inclusion APIs

        [HttpPost("procedure-inclusion/create")]
        public async Task<IActionResult> CreateProcedureInclusion([FromBody] ProcedureInclusionRequestDto request)
        {
            var result = await _roleService.CreateProcedureInclusionAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create inclusion" });

            return Ok(new { success = true, message = "Procedure inclusion created successfully" });
        }

        [HttpPut("procedure-inclusion/update")]
        public async Task<IActionResult> UpdateProcedureInclusion([FromBody] ProcedureInclusionRequestDto request)
        {
            var result = await _roleService.UpdateProcedureInclusionAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update inclusion" });

            return Ok(new { success = true, message = "Procedure inclusion updated successfully" });
        }

        [HttpDelete("procedure-inclusion/delete/{id}")]
        public async Task<IActionResult> DeleteProcedureInclusion(int id)
        {
            var result = await _roleService.DeleteProcedureInclusionAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete inclusion" });

            return Ok(new { success = true, message = "Procedure inclusion deleted successfully" });
        }

        [HttpGet("procedure-inclusion/list/{procedureId}")]
        public async Task<IActionResult> GetProcedureInclusions(int procedureId)
        {
            var data = await _roleService.GetProcedureInclusionsAsync(procedureId);

            return Ok(new { success = true, data });
        }

        #endregion

        #region Procedure Exclusion APIs

        [HttpPost("procedure-exclusion/create")]
        public async Task<IActionResult> CreateProcedureExclusion([FromBody] ProcedureExclusionRequestDto request)
        {
            var result = await _roleService.CreateProcedureExclusionAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create exclusion" });

            return Ok(new { success = true, message = "Procedure exclusion created successfully" });
        }

        [HttpPut("procedure-exclusion/update")]
        public async Task<IActionResult> UpdateProcedureExclusion([FromBody] ProcedureExclusionRequestDto request)
        {
            var result = await _roleService.UpdateProcedureExclusionAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update exclusion" });

            return Ok(new { success = true, message = "Procedure exclusion updated successfully" });
        }

        [HttpDelete("procedure-exclusion/delete/{id}")]
        public async Task<IActionResult> DeleteProcedureExclusion(int id)
        {
            var result = await _roleService.DeleteProcedureExclusionAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete exclusion" });

            return Ok(new { success = true, message = "Procedure exclusion deleted successfully" });
        }

        [HttpGet("procedure-exclusion/list/{procedureId}")]
        public async Task<IActionResult> GetProcedureExclusions(int procedureId)
        {
            var data = await _roleService.GetProcedureExclusionsAsync(procedureId);

            return Ok(new { success = true, data });
        }

        #endregion

        #region Procedure FAQ APIs

        [HttpPost("procedure-faq/create")]
        public async Task<IActionResult> CreateProcedureFaq([FromBody] ProcedureFaqRequestDto request)
        {
            var result = await _roleService.CreateProcedureFaqAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create FAQ" });

            return Ok(new { success = true, message = "FAQ created successfully" });
        }

        [HttpPut("procedure-faq/update")]
        public async Task<IActionResult> UpdateProcedureFaq([FromBody] ProcedureFaqRequestDto request)
        {
            var result = await _roleService.UpdateProcedureFaqAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to update FAQ" });

            return Ok(new { success = true, message = "FAQ updated successfully" });
        }

        [HttpDelete("procedure-faq/delete/{id}")]
        public async Task<IActionResult> DeleteProcedureFaq(int id)
        {
            var result = await _roleService.DeleteProcedureFaqAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete FAQ" });

            return Ok(new { success = true, message = "FAQ deleted successfully" });
        }

        [HttpGet("procedure-faq/list/{procedureId}")]
        public async Task<IActionResult> GetProcedureFaqs(int procedureId)
        {
            var data = await _roleService.GetProcedureFaqsAsync(procedureId);

            return Ok(new { success = true, data });
        }

        #endregion

        #region Hospital Procedure Mapping APIs

        [HttpPost("hospital-procedure/create")]
        public async Task<IActionResult> CreateHospitalProcedureMapping([FromBody] HospitalProcedureMappingRequestDto request)
        {
            var result = await _roleService.CreateHospitalProcedureMappingAsync(request);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to create mapping" });

            return Ok(new { success = true, message = "Hospital Procedure Mapping created successfully" });
        }

        [HttpGet("hospital-procedure/list")]
        public async Task<IActionResult> GetHospitalProcedureMappings()
        {
            var data = await _roleService.GetHospitalProcedureMappingsAsync();

            return Ok(new { success = true, data });
        }

        [HttpDelete("hospital-procedure/delete/{id}")]
        public async Task<IActionResult> DeleteHospitalProcedureMapping(int id)
        {
            var result = await _roleService.DeleteHospitalProcedureMappingAsync(id);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to delete mapping" });

            return Ok(new { success = true, message = "Hospital Procedure Mapping deleted successfully" });
        }

        #endregion

        #region Notification

        [HttpPost("notification/create")]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationRequestDto request)
        {
            var result = await _roleService.CreateNotificationAsync(request);
            return Ok(new { success = result, message = "Notification created" });
        }

        [HttpGet("notification/list/{userId}")]
        public async Task<IActionResult> GetNotifications(int userId)
        {
            var data = await _roleService.GetNotificationsAsync(userId);
            return Ok(new { success = true, data });
        }

        [HttpPut("notification/read/{id}")]
        public async Task<IActionResult> MarkNotificationRead(int id)
        {
            var result = await _roleService.MarkNotificationReadAsync(id);
            return Ok(new { success = result, message = "Notification marked as read" });
        }

        #endregion

        #region Package Moderation

        [HttpPut("package-moderation/review")]
        public async Task<IActionResult> ReviewPackage([FromBody] PackageModerationRequestDto request)
        {
            var result = await _roleService.ReviewPackageModerationAsync(request);

            return Ok(new { success = result, message = "Package reviewed successfully" });
        }

        [HttpGet("package-moderation/list")]
        public async Task<IActionResult> GetPackageModerations()
        {
            var data = await _roleService.GetPackageModerationsAsync();

            return Ok(new { success = true, data });
        }


        #endregion

        #region Hospital Management

        [HttpPost("hospital/create")]
        public async Task<IActionResult> CreateHospital([FromBody] HospitalCreateRequestDto request)
        {
            var result = await _roleService.CreateHospitalAsync(request);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to create hospital" });

            return Ok(new { success = true, message = "Hospital created successfully" });
        }

        [HttpPut("hospital/update")]
        public async Task<IActionResult> UpdateHospital([FromBody] HospitalCreateRequestDto request)
        {
            var result = await _roleService.UpdateHospitalAsync(request);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to update hospital" });

            return Ok(new { success = true, message = "Hospital updated successfully" });
        }

        [HttpPatch("hospital/{id}/verify")]
        public async Task<IActionResult> VerifyHospital(int id, [FromQuery] bool isVerified = true)
        {
            var result = await _roleService.SetHospitalVerificationAsync(id, isVerified);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to update verification status" });

            return Ok(new { success = true, message = "Hospital verification status updated" });
        }

        [HttpPatch("hospital/{id}/status")]
        public async Task<IActionResult> SetHospitalStatus(int id, [FromQuery] bool isActive)
        {
            var result = await _roleService.SetHospitalStatusAsync(id, isActive);
            if (!result)
                return BadRequest(new { success = false, message = "Failed to update hospital status" });

            return Ok(new { success = true, message = "Hospital status updated" });
        }

        [HttpGet("hospital/list")]
        public async Task<IActionResult> GetHospitals()
        {
            var data = await _roleService.GetHospitalsAsync();
            return Ok(new { success = true, data });
        }

        [HttpGet("hospital/{id}")]
        public async Task<IActionResult> GetHospitalById(int id)
        {
            var data = await _roleService.GetHospitalByIdAsync(id);
            if (data == null)
                return NotFound(new { success = false, message = "Hospital not found" });

            return Ok(new { success = true, data });
        }
        [HttpGet("hospital/{id}/performance")]
        public async Task<IActionResult> GetHospitalPerformance(int id)
        {
            var data = await _roleService.GetHospitalPerformanceAsync(id);
            if (data == null)
                return NotFound(new { success = false, message = "Hospital not found" });

            return Ok(new { success = true, data });
        }

        #endregion
    }
}