import { IBook } from './i-book';

export interface IBookDetail extends IBook {
  authorId: number;
  categoryId: number;
  publisherId: number;
  quantity: number;
  userBoughtBook: boolean;
  userHasRated: boolean;
}
