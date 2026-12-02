"use strict";
var __extends = (this && this.__extends) || (function () {
    var extendStatics = function (d, b) {
        extendStatics = Object.setPrototypeOf ||
            ({ __proto__: [] } instanceof Array && function (d, b) { d.__proto__ = b; }) ||
            function (d, b) { for (var p in b) if (Object.prototype.hasOwnProperty.call(b, p)) d[p] = b[p]; };
        return extendStatics(d, b);
    };
    return function (d, b) {
        if (typeof b !== "function" && b !== null)
            throw new TypeError("Class extends value " + String(b) + " is not a constructor or null");
        extendStatics(d, b);
        function __() { this.constructor = d; }
        d.prototype = b === null ? Object.create(b) : (__.prototype = b.prototype, new __());
    };
})();
Object.defineProperty(exports, "__esModule", { value: true });
exports.CompanyTutorTableSearch = exports.CompanyTableSearch = exports.TutorTableSearch = void 0;
var table_search_1 = require("./table-search");
var TutorTableSearch = /** @class */ (function (_super) {
    __extends(TutorTableSearch, _super);
    function TutorTableSearch() {
        var _this = _super !== null && _super.apply(this, arguments) || this;
        _this.profileFilter = 'All';
        _this.dbsFilter = 'All';
        return _this;
    }
    return TutorTableSearch;
}(table_search_1.TableSearch));
exports.TutorTableSearch = TutorTableSearch;
var CompanyTableSearch = /** @class */ (function (_super) {
    __extends(CompanyTableSearch, _super);
    function CompanyTableSearch() {
        var _this = _super !== null && _super.apply(this, arguments) || this;
        _this.profileFilter = 'All';
        return _this;
    }
    return CompanyTableSearch;
}(table_search_1.TableSearch));
exports.CompanyTableSearch = CompanyTableSearch;
var CompanyTutorTableSearch = /** @class */ (function (_super) {
    __extends(CompanyTutorTableSearch, _super);
    function CompanyTutorTableSearch() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    return CompanyTutorTableSearch;
}(table_search_1.TableSearch));
exports.CompanyTutorTableSearch = CompanyTutorTableSearch;
//# sourceMappingURL=tutor-table-search.model.js.map