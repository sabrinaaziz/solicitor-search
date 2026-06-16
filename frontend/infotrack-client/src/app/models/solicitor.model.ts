export interface Solicitor {
  id: number;
  name: string;
  location: string;
  address?: string;
  phone?: string;
  website?: string;
  emailLink?: string;
  description?: string;
  rating?: number;
  profileUrl?: string;
  scrapedAt: string;
}

export interface SearchResultDto {
  historyId: number;
  searchDate: string;
  locations: string[];
  totalResults: number;
  solicitors: Solicitor[];
  newSolicitors: string[];
}

export interface SearchHistorySummaryDto {
  id: number;
  searchDate: string;
  locations: string[];
  totalResults: number;
}

