export interface ReviewDto {
  id: number;
  userDisplayName: string;
  userImageUrl: string;
  rating: number;
  comment: string;
  createdAtUtc: string;
}

export interface CreateReviewDto {
  rating: number;
  comment: string;
}
