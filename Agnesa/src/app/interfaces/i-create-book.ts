export interface ICreateBook {
  name: string;
  articleCode: string;
  description: string;
  isbn: string;
  numberOfPages: number;
  publicationYear: number;
  categoryId: number;
  publisherId: number;
  authorId: number;
  price: number;
  quantity: number;
  image?: string | null;
}
