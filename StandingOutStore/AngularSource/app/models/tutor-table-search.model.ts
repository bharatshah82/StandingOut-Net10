import { TableSearch } from "./table-search";

export class TutorTableSearch extends TableSearch {
    profileFilter: string = 'All';
    dbsFilter: string = 'All';
}

export class CompanyTableSearch extends TableSearch {
    profileFilter: string = 'All';
}
export class CompanyTutorTableSearch extends TableSearch {
    companyId: any;
}