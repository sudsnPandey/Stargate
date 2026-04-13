export interface Person {
  personId: number;
  name: string;
  currentRank: string | null;
  currentDutyTitle: string | null;
  careerStartDate: string | null;
  careerEndDate: string | null;
}

export interface BaseResponse {
  success: boolean;
  message: string;
  responseCode: number;
}
export interface CreatePersonResponse extends BaseResponse {
  id: number;
}

export interface CreateDutyResponse extends BaseResponse {
  id: number;
}

export interface GetAllPersonsResponse extends BaseResponse{
  people: Person[];
}

export interface PersonResponse extends BaseResponse {
  person: Person,
}
