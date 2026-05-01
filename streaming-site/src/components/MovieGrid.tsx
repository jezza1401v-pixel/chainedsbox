"use client";

import { useState, useMemo } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Play, Star, Calendar, Film, X } from 'lucide-react';
import { movies, Movie } from '@/data/movies';

type SortOption = 'latest' | 'top-rated' | 'genre' | 'alpha';

export default function MovieGrid() {
  const [sortBy, setSortBy] = useState<SortOption>('latest');
  const [hoveredId, setHoveredId] = useState<number | null>(null);
  const [playingMovie, setPlayingMovie] = useState<Movie | null>(null);

  const sortedMovies = useMemo(() => {
    const sorted = [...movies];
    switch (sortBy) {
      case 'latest':
        return sorted.sort((a, b) => b.year - a.year);
      case 'top-rated':
        return sorted.sort((a, b) => b.rating - a.rating);
      case 'genre':
        return sorted.sort((a, b) => a.genre.localeCompare(b.genre));
      case 'alpha':
        return sorted.sort((a, b) => a.title.localeCompare(b.title));
      default:
        return sorted;
    }
  }, [sortBy]);

  return (
    <>
      <div className="w-full max-w-7xl mx-auto px-4 py-12 relative z-10">

        {/* Controls Header */}
        <div className="flex flex-col md:flex-row justify-between items-center mb-12 gap-4 bg-black/40 p-6 rounded-2xl backdrop-blur-md border border-white/10">
          <h2 className="text-3xl font-bold text-white flex items-center gap-3">
            <Film className="text-[#9146FF]" />
            Catalogue
          </h2>

          <div className="flex items-center gap-3">
            <span className="text-gray-400 text-sm font-medium">Trier par:</span>
            <div className="flex bg-black/50 p-1 rounded-xl border border-white/5">
              {[
                { id: 'latest', label: 'Récent' },
                { id: 'top-rated', label: 'Mieux Notés' },
                { id: 'genre', label: 'Genre' },
                { id: 'alpha', label: 'A-Z' }
              ].map((option) => (
                <button
                  key={option.id}
                  onClick={() => setSortBy(option.id as SortOption)}
                  className={`px-4 py-2 rounded-lg text-sm font-medium transition-all duration-300 ${
                    sortBy === option.id
                      ? 'bg-[#9146FF] text-white shadow-[0_0_15px_rgba(145,70,255,0.5)]'
                      : 'text-gray-400 hover:text-white hover:bg-white/5'
                  }`}
                >
                  {option.label}
                </button>
              ))}
            </div>
          </div>
        </div>

        {/* Grid */}
        <motion.div
          layout
          className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-8"
        >
          <AnimatePresence mode="popLayout">
            {sortedMovies.map((movie) => (
              <motion.div
                layout
                key={movie.id}
                initial={{ opacity: 0, scale: 0.8 }}
                animate={{ opacity: 1, scale: 1 }}
                exit={{ opacity: 0, scale: 0.8 }}
                transition={{ duration: 0.4, type: "spring", bounce: 0.3 }}
                onMouseEnter={() => setHoveredId(movie.id)}
                onMouseLeave={() => setHoveredId(null)}
                className="relative group rounded-2xl overflow-hidden bg-black/50 border border-white/10 hover:border-[#9146FF]/50 transition-colors duration-300"
              >
                {/* Image Container */}
                <div className="relative aspect-[2/3] overflow-hidden">
                  <img
                    src={movie.image}
                    alt={movie.title}
                    className="w-full h-full object-cover transition-transform duration-700 group-hover:scale-110"
                  />
                  <div className="absolute inset-0 bg-gradient-to-t from-black via-black/50 to-transparent opacity-80" />

                  {/* Hover Play Button */}
                  <div className={`absolute inset-0 flex items-center justify-center transition-all duration-300 ${hoveredId === movie.id ? 'opacity-100 scale-100' : 'opacity-0 scale-50'}`}>
                    <button
                      onClick={() => setPlayingMovie(movie)}
                      className="bg-[#9146FF] text-white rounded-full p-4 shadow-[0_0_30px_rgba(145,70,255,0.6)] transform hover:scale-110 transition-transform"
                    >
                      <Play fill="currentColor" size={24} />
                    </button>
                  </div>

                  {/* Badges */}
                  <div className="absolute top-4 left-4 flex gap-2">
                    <span className="bg-[#9146FF] text-white text-xs font-bold px-3 py-1 rounded-full shadow-lg">
                      {movie.genre}
                    </span>
                  </div>
                  <div className="absolute top-4 right-4 flex gap-2">
                    <span className="bg-black/60 backdrop-blur-md border border-white/10 text-white text-xs font-bold px-2 py-1 rounded-lg flex items-center gap-1">
                      <Star size={12} className="text-yellow-400" fill="currentColor" />
                      {movie.rating}
                    </span>
                  </div>
                </div>

                {/* Content */}
                <div className="absolute bottom-0 left-0 right-0 p-6 translate-y-4 group-hover:translate-y-0 transition-transform duration-300">
                  <h3 className="text-xl font-bold text-white mb-2 line-clamp-1">{movie.title}</h3>

                  <div className="flex items-center gap-4 text-sm text-gray-300 mb-3">
                    <span className="flex items-center gap-1">
                      <Calendar size={14} className="text-[#9146FF]" />
                      {movie.year}
                    </span>
                  </div>

                  <p className="text-sm text-gray-400 line-clamp-2 opacity-0 group-hover:opacity-100 transition-opacity duration-300 delay-100">
                    {movie.description}
                  </p>
                </div>
              </motion.div>
            ))}
          </AnimatePresence>
        </motion.div>
      </div>

      {/* Video Player Modal */}
      <AnimatePresence>
        {playingMovie && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 z-50 flex items-center justify-center bg-black/95 backdrop-blur-lg"
          >
            <button
              onClick={() => setPlayingMovie(null)}
              className="absolute top-6 right-6 text-white/70 hover:text-white transition-colors bg-white/10 hover:bg-white/20 p-2 rounded-full"
            >
              <X size={32} />
            </button>

            <div className="w-full max-w-6xl aspect-video px-4">
              {playingMovie.videoUrl ? (
                <video
                  src={playingMovie.videoUrl}
                  controls
                  autoPlay
                  className="w-full h-full rounded-2xl shadow-[0_0_50px_rgba(145,70,255,0.2)] border border-white/10 bg-black"
                />
              ) : (
                <div className="w-full h-full flex flex-col items-center justify-center rounded-2xl border border-white/10 bg-black/50 text-white gap-4">
                  <Film size={64} className="text-gray-600" />
                  <p className="text-xl text-gray-400">Aucun fichier vidéo trouvé pour ce film.</p>
                  <p className="text-sm text-gray-500">Ajoutez le fichier dans <code className="bg-black/50 px-2 py-1 rounded">public{playingMovie.videoUrl || `/movies/${playingMovie.title.toLowerCase().replace(/ /g, '_')}.mp4`}</code></p>
                </div>
              )}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </>
  );
}
