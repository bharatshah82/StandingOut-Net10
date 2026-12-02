export class PromoCode {
    promoCodeId: string;
    name: string;
    type: string;
    amountOff: number;
    percentOff: number;
    maxUses: number;
}

export class VoucherCode {
    voucherCodeId: string;
    voucherCodeValue: string;
    percentageDiscount: number;
    startDate: Date;
    endDate: Date;
    usedCount: number;

}