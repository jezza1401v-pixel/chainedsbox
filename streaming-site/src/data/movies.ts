export interface Movie {
  id: number;
  title: string;
  genre: string;
  year: number;
  rating: number;
  image: string;
  description: string;
  videoUrl?: string; // Local path to the video file in public/movies
}

export const movies: Movie[] = [
  {
    id: 1,
    title: "Interstellar",
    genre: "Sci-Fi",
    year: 2014,
    rating: 8.6,
    image: "https://picsum.photos/seed/interstellar/400/600",
    description: "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
    videoUrl: "/movies/interstellar.mp4"
  },
  {
    id: 2,
    title: "The Dark Knight",
    genre: "Action",
    year: 2008,
    rating: 9.0,
    image: "https://picsum.photos/seed/batman/400/600",
    description: "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
    videoUrl: "/movies/dark_knight.mp4"
  },
  {
    id: 3,
    title: "Inception",
    genre: "Sci-Fi",
    year: 2010,
    rating: 8.8,
    image: "https://picsum.photos/seed/inception/400/600",
    description: "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
    videoUrl: "/movies/inception.mp4"
  },
  {
    id: 4,
    title: "Pulp Fiction",
    genre: "Crime",
    year: 1994,
    rating: 8.9,
    image: "https://picsum.photos/seed/pulp/400/600",
    description: "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.",
    videoUrl: "/movies/pulp_fiction.mp4"
  },
  {
    id: 5,
    title: "The Matrix",
    genre: "Sci-Fi",
    year: 1999,
    rating: 8.7,
    image: "https://picsum.photos/seed/matrix/400/600",
    description: "When a beautiful stranger leads computer hacker Neo to a forbidding underworld, he discovers the shocking truth--the life he knows is the elaborate deception of an evil cyber-intelligence.",
    videoUrl: "/movies/the_matrix.mp4"
  },
  {
    id: 6,
    title: "Gladiator",
    genre: "Action",
    year: 2000,
    rating: 8.5,
    image: "https://picsum.photos/seed/gladiator/400/600",
    description: "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family and sent him into slavery.",
    videoUrl: "/movies/gladiator.mp4"
  },
  {
    id: 7,
    title: "Blade Runner 2049",
    genre: "Sci-Fi",
    year: 2017,
    rating: 8.0,
    image: "https://picsum.photos/seed/bladerunner/400/600",
    description: "Young Blade Runner K's discovery of a long-buried secret leads him to track down former Blade Runner Rick Deckard, who's been missing for thirty years.",
    videoUrl: "/movies/blade_runner_2049.mp4"
  },
  {
    id: 8,
    title: "Parasite",
    genre: "Thriller",
    year: 2019,
    rating: 8.5,
    image: "https://picsum.photos/seed/parasite/400/600",
    description: "Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.",
    videoUrl: "/movies/parasite.mp4"
  },
  {
    id: 9,
    title: "Mad Max: Fury Road",
    genre: "Action",
    year: 2015,
    rating: 8.1,
    image: "https://picsum.photos/seed/madmax/400/600",
    description: "In a post-apocalyptic wasteland, a woman rebels against a tyrannical ruler in search for her homeland with the aid of a group of female prisoners, a psychotic worshiper, and a drifter named Max.",
    videoUrl: "/movies/mad_max_fury_road.mp4"
  },
  {
    id: 10,
    title: "The Silence of the Lambs",
    genre: "Thriller",
    year: 1991,
    rating: 8.6,
    image: "https://picsum.photos/seed/silence/400/600",
    description: "A young F.B.I. cadet must receive the help of an incarcerated and manipulative cannibal killer to help catch another serial killer, a madman who skins his victims.",
    videoUrl: "/movies/silence_of_the_lambs.mp4"
  }
];
