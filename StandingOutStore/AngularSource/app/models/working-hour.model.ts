export interface WorkingHour {

    day: number;

    shortName: string;

    dayName: string;

    enabled: boolean;

    slots: WorkingSlot[];

}


export interface WorkingSlot {

    startTime: string;

    endTime: string;

}