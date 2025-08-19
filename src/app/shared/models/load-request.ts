export type LoadRequest = {
  skip: number;
  take: number;
  sortField?: string | null;
  descending?: boolean;
};
