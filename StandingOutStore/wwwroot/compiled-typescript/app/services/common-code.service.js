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
exports.CommonCodeService = void 0;
var core_1 = require("@angular/core");
var http_1 = require("@angular/common/http");
var index_1 = require("../helpers/index");
var CommonCodeService = /** @class */ (function () {
    function CommonCodeService(http) {
        this.http = http;
        this.serviceHelper = new index_1.ServiceHelper();
    }
    CommonCodeService.prototype.getSubscriptionFeatures = function () {
        return this.http.get(this.serviceHelper.baseApi + '/api/subscriptionFeatures/getSubscriptionFeatures', { headers: this.serviceHelper.buildHeader() });
    };
    CommonCodeService.prototype.getSubscriptionFeaturesBySubscriptonId = function (id) {
        return this.http.get(this.serviceHelper.baseApi + '/api/subscriptionFeatures/getSubscriptionFeatures/' + id, { headers: this.serviceHelper.buildHeader() });
    };
    CommonCodeService = __decorate([
        core_1.Injectable(),
        __metadata("design:paramtypes", [http_1.HttpClient])
    ], CommonCodeService);
    return CommonCodeService;
}());
exports.CommonCodeService = CommonCodeService;
//# sourceMappingURL=common-code.service.js.map