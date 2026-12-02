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
exports.DocumentAssessmentModalComponent = void 0;
var core_1 = require("@angular/core");
var forms_1 = require("@angular/forms");
var ngx_toastr_1 = require("ngx-toastr");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var DocumentAssessmentModalComponent = /** @class */ (function () {
    function DocumentAssessmentModalComponent(toastr, formBuilder, activeModal) {
        this.toastr = toastr;
        this.formBuilder = formBuilder;
        this.activeModal = activeModal;
        this.submitted = false;
    }
    DocumentAssessmentModalComponent.prototype.ngOnInit = function () {
        var _a;
        debugger;
        var today = new Date(this.shareDate);
        var formattedDate = today.toISOString().split('T')[0]; // yyyy-MM-dd
        this.assessmentForm = this.formBuilder.group({
            documentTitle: [(_a = this.documentTitle) === null || _a === void 0 ? void 0 : _a.split('.')[0], forms_1.Validators.required],
            courseCode: ['', forms_1.Validators.required],
            moduleLeader: [this.tutorName, null],
            sharedDate: [formattedDate, null],
            completionDate: ['', forms_1.Validators.required]
        });
    };
    Object.defineProperty(DocumentAssessmentModalComponent.prototype, "f", {
        get: function () {
            return this.assessmentForm.controls;
        },
        enumerable: false,
        configurable: true
    });
    DocumentAssessmentModalComponent.prototype.submit = function () {
        debugger;
        this.submitted = true;
        // validation check
        if (this.assessmentForm.invalid) {
            return;
        }
        var payload = this.assessmentForm.value;
        this.activeModal.close(payload);
    };
    DocumentAssessmentModalComponent.prototype.closeModal = function () {
        this.activeModal.dismiss(null);
    };
    ;
    DocumentAssessmentModalComponent = __decorate([
        core_1.Component({
            selector: 'app-document-assessment-modal',
            templateUrl: './document-assessment-modal.component.html',
            styleUrls: ['./document-assessment-modal.component.css']
        }),
        __metadata("design:paramtypes", [ngx_toastr_1.ToastrService, forms_1.FormBuilder, ng_bootstrap_1.NgbActiveModal])
    ], DocumentAssessmentModalComponent);
    return DocumentAssessmentModalComponent;
}());
exports.DocumentAssessmentModalComponent = DocumentAssessmentModalComponent;
//# sourceMappingURL=document-assessment-modal.component.js.map