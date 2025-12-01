export interface UpdateTravelDetails {
    travelId: number;          // Unique ID for the travel record
    comments: string;          // Comments or additional information
    status: string;            // Travel status (e.g., "Approved", "Rejected")
  }