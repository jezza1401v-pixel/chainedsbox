import ThreeDBackground from "@/components/ThreeDBackground";
import MovieGrid from "@/components/MovieGrid";
import { Play } from "lucide-react";

export default function Home() {
  return (
    <main className="relative min-h-screen selection:bg-[#9146FF] selection:text-white">
      {/* 3D Background */}
      <ThreeDBackground />

      {/* Foreground Content */}
      <div className="relative z-10 w-full flex flex-col items-center">

        {/* Hero Section */}
        <section className="w-full min-h-[70vh] flex flex-col items-center justify-center text-center px-4 relative">

          <div className="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-white/5 border border-white/10 text-[#A970FF] text-sm font-medium mb-8 backdrop-blur-sm animate-fade-in-up">
            <span className="relative flex h-3 w-3">
              <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-[#9146FF] opacity-75"></span>
              <span className="relative inline-flex rounded-full h-3 w-3 bg-[#9146FF]"></span>
            </span>
            Local Streaming Only
          </div>

          <h1 className="text-5xl md:text-7xl lg:text-8xl font-black text-transparent bg-clip-text bg-gradient-to-r from-white via-gray-200 to-gray-500 mb-6 tracking-tighter drop-shadow-2xl">
            Le Meilleur Site<br />
            de <span className="text-transparent bg-clip-text bg-gradient-to-r from-[#9146FF] to-[#A970FF]">Streaming</span>
          </h1>

          <p className="text-lg md:text-xl text-gray-400 max-w-2xl mb-12 font-medium">
            Découvrez une expérience de visionnage locale ultime avec une interface 3D interactive et un tri intelligent.
          </p>

          <button className="group relative inline-flex items-center gap-3 px-8 py-4 bg-[#9146FF] text-white rounded-full font-bold text-lg overflow-hidden transition-all hover:scale-105 hover:shadow-[0_0_40px_rgba(145,70,255,0.6)]">
            <div className="absolute inset-0 bg-white/20 translate-y-full group-hover:translate-y-0 transition-transform duration-300 ease-in-out" />
            <Play fill="currentColor" size={20} className="relative z-10" />
            <span className="relative z-10">Commencer à regarder</span>
          </button>

          {/* Scroll indicator */}
          <div className="absolute bottom-10 left-1/2 -translate-x-1/2 flex flex-col items-center gap-2 text-gray-500 animate-bounce">
            <span className="text-xs font-bold uppercase tracking-widest">Scroll</span>
            <div className="w-[1px] h-12 bg-gradient-to-b from-[#9146FF] to-transparent" />
          </div>

        </section>

        {/* Movie Grid Section */}
        <section className="w-full bg-gradient-to-b from-transparent via-black/80 to-black pb-24">
          <MovieGrid />
        </section>

      </div>
    </main>
  );
}
