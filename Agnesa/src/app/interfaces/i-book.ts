export interface IBook {
  id: number;
  bookName: string;
  articleCode: string;
  description: string;
  isbn: string;
  numberOfPages: number;
  publicationYear: number;
  category: string;
  publisher: string;
  author: string;
  price: number;
  image: string | null;
  rating: number | null;
  discount: number;
  discountName?: string | null;
  discountDateTo?: string | null;
}
