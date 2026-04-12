export interface Person {
  personId: number;
  name: string;
  currentRank: string;
  currentDutyTitle: string;
  careerStartDate: string;
  careerEndDate: string;
}

export interface BaseResponse {
  success: boolean;
  message: string;
  responseCode: number;
}
export interface CreatePersonResponse extends BaseResponse {
  id: number;
}

export interface GetAllPersonsResponse extends BaseResponse{
  people: Person[];
}
