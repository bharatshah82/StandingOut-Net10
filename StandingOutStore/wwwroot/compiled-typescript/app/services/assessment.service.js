"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.AssessmentService = void 0;
var core_1 = require("@angular/core");
var http_1 = require("@angular/common/http");
var index_1 = require("../helpers/index");
var AssessmentService = /** @class */ (function () {
    function AssessmentService(http) {
        this.http = http;
        this.serviceHelper = new index_1.ServiceHelper();
    }
    AssessmentService.prototype.upsertAssessmentTag = function (tag) {
        return this.http.post(this.serviceHelper.baseApi + '/api/sessionDocuments/upsertAssessmentTag', tag, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.getAssessmentTagById = function (id) {
        return this.http.get(this.serviceHelper.baseApi + '/api/sessionDocuments/getAssessmentTagById/' + id, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.getAssessmentTag = function (id, type) {
        return this.http.get(this.serviceHelper.baseApi + ("/api/sessionDocuments/getAssessmentTag/" + id + "/") + type, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.removeAssessmentTagByFileId = function (id) {
        return this.http.delete(this.serviceHelper.baseApi + '/api/sessionDocuments/removeAssessmentTagByFileId/' + id, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.getAssessments = function (searchParams) {
        return this.http.post(this.serviceHelper.baseApi + '/api/sessionDocuments/getAssessments', searchParams, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.getAssessmentFile = function (id, fileId) {
        return this.http.get(this.serviceHelper.baseApi + ("/api/sessionDocuments/getAssessmentFile/" + id + "/" + fileId), { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.submitAssessment = function (id, fileId) {
        return this.http.get(this.serviceHelper.baseApi + ("/api/sessionDocuments/submitAssessment/" + id + "/" + fileId), { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService.prototype.confirmAssessment = function (confirmAssessment) {
        return this.http.post(this.serviceHelper.baseApi + '/api/sessionDocuments/confirmAssessment', confirmAssessment, { headers: this.serviceHelper.buildHeader() });
    };
    AssessmentService = __decorate([
        core_1.Injectable({
            providedIn: 'root'
        }),
        __metadata("design:paramtypes", [http_1.HttpClient])
    ], AssessmentService);
    return AssessmentService;
}());
exports.AssessmentService = AssessmentService;
//# sourceMappingURL=assessment.service.js.map