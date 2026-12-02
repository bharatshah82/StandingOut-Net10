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
exports.StudentInviteModalComponent = void 0;
var core_1 = require("@angular/core");
var ng_bootstrap_1 = require("@ng-bootstrap/ng-bootstrap");
var ngx_toastr_1 = require("ngx-toastr");
var StudentInviteModalComponent = /** @class */ (function () {
    function StudentInviteModalComponent(activeModal, toastr) {
        this.activeModal = activeModal;
        this.toastr = toastr;
    }
    StudentInviteModalComponent.prototype.validateEmail = function (emailIds) {
        var regularExpression = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
        for (var i = 0; i < emailIds.length; i++) {
            var isEmailValid = regularExpression.test(String(emailIds[i]).toLowerCase());
            if (!isEmailValid) {
                this.toastr.error('Please enter valid email address!');
                return false;
            }
        }
        return true;
    };
    StudentInviteModalComponent.prototype.submit = function () {
        if (this.selectedAgeGroup == undefined || this.selectedAgeGroup == '') {
            this.toastr.error('Please select age group!');
            return;
        }
        if (this.bulkEmailString == undefined || this.bulkEmailString == '') {
            this.toastr.error('Please enter email!');
            return;
        }
        if ((this.bulkEmailString != undefined && this.bulkEmailString != '') && (this.selectedAgeGroup != undefined && this.selectedAgeGroup != '')) {
            var emailIds = this.bulkEmailString.split(",").map(function (x) { return x.trim(); }).filter(function (x) { return x !== ''; });
            if (this.validateEmail(emailIds)) {
                var result = { emailIds: emailIds, ageGroup: this.selectedAgeGroup };
                this.activeModal.close(result);
            }
        }
    };
    StudentInviteModalComponent.prototype.closeModal = function () {
        this.activeModal.dismiss(null);
    };
    StudentInviteModalComponent.prototype.onFileSelected = function (event) {
        var _this = this;
        var file = event.target.files[0];
        if (!file)
            return;
        var reader = new FileReader();
        reader.onload = function (e) {
            var content = e.target.result;
            content = content.replace(/\r?\n/g, ',');
            var emails = content
                .split(',')
                .map(function (x) { return x.trim(); })
                .filter(function (x) { return x.length > 0; });
            if (emails.length === 0) {
                _this.toastr.error('File does not contain valid emails');
                return;
            }
            if (_this.validateEmail(emails)) {
                _this.bulkEmailString = emails.join(', ');
            }
        };
        reader.onerror = function () {
            _this.toastr.error('Error reading file');
        };
        reader.readAsText(file);
    };
    StudentInviteModalComponent = __decorate([
        core_1.Component({
            selector: 'app-student-invite-modal',
            templateUrl: 'student-invite-modal.html',
            styleUrls: ['student-invite-modal.css'],
        }),
        __metadata("design:paramtypes", [ng_bootstrap_1.NgbActiveModal, ngx_toastr_1.ToastrService])
    ], StudentInviteModalComponent);
    return StudentInviteModalComponent;
}());
exports.StudentInviteModalComponent = StudentInviteModalComponent;
//# sourceMappingURL=student-invite-modal.js.map