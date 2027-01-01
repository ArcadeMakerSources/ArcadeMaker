# ArcadeMaker
<img width="300" height="180" alt="auto completion" src="https://github.com/user-attachments/assets/fd03df92-fc16-4f92-af01-ce06ace1d5e0" />
<img width="300" height="180" alt="rbr_ss22" src="https://github.com/user-attachments/assets/47f31333-a110-4b13-900b-b54ffabc581c" />
<img width="300" height="180" alt="rbr_ss3" src="https://github.com/user-attachments/assets/c6430cca-10ea-47fd-aa70-b18b0d80bd61" />
<img width="300" height="180" alt="rbr_ss1" src="https://github.com/user-attachments/assets/849d9827-a560-4565-bfa7-a6636ba96314" />

(There are more screenshots at the end of this README)

**A gameplay video of a little game that I made using the engine:**

[![A little game that I made using the engine](https://img.youtube.com/vi/KRDHFFZZdIQ/0.jpg)](https://www.youtube.com/watch?v=KRDHFFZZdIQ "A little game that I made using the engine")

**A video that shows how to create a simple game:**

[![A video that shows how to create a simple game](https://img.youtube.com/vi/h_AnUg4yJWs/0.jpg)](https://www.youtube.com/watch?v=h_AnUg4yJWs "A video that shows how to create a simple game")

ArcadeMaker is a simple 2D cross‑platform game engine that includes its own programming language (its prototype is called Exp) and an integrated IDE.  
The engine and IDE themselves are written in C#, but the language you use inside ArcadeMaker to program your games is my custom language, not C#.

The graphics and audio backend is powered by MonoGame, which allows exporting to desktop, mobile, and consoles. MonoGame is also planned to add a web platform support.

This project is not finished yet.  
But since I have very little time to work on it, I decided to open‑source it in the hope that others will find it interesting and help turn it into something real.

ArcadeMaker is based on GameMaker 8, so if you’ve ever used it, you’ll find it very easy to learn.

---

# Project Background

ArcadeMaker has been built in several stages over the span of a few years, and different parts of it were written at very different points in my programming journey.

- Most of the IDE project was written about three years ago, when my programming skills were very different from what they are today.  
- The Exp language was created after the IDE, but still before the current core engine and before the MonoGame implementation existed.

Originally, ArcadeMaker started as a C#‑based engine where users wrote their game logic directly in C#. After leaving the project for a while, I eventually created my own programming language and decided to return to ArcadeMaker - replacing the old C# scripting layer with my language and rewriting the core engine around it.

---

# Documentation

ArcadeMaker has an extensive documentation directory covering the project, its architecture, the Exp programming language, the engine API, and more.

One of the most important parts is the **Libraries Documentation**, which provides a comprehensive reference of the functions and classes available in Exp. It covers everything from engine-specific libraries to the standard library and other available libraries, with summaries of their functionality.

Whether you're learning how to use the engine, looking for a specific function, exploring the language, or interested in contributing, make sure to check out the `doc` directory in the repository. It's the best place to start (together with the [example projects](https://github.com/ArcadeMakerSources/ArcadeMaker/tree/master/tests/Example%20Projects))!
And anyway - feel free to ask any question you have at any time!

---

# How to Build

1. Clone the repository.  
2. Open the solution in your preferred C# IDE (Visual Studio, Rider, or VS Code).  
3. Restore NuGet packages.  
4. Build the project.  
5. Run the IDE project to start ArcadeMaker.
6. (Optionally) - After the IDE is loaded, go to "File -> Open Project" to load an example project from "tests/Example Projects".

---

# Contributing

Contributions of all kinds are appreciated:
- Code improvements  
- Bug fixes  
- Documentation  
- Feature proposals  
- Engine backend implementations  
- Language design ideas

I really want this project to have its own little community!

Before submitting a pull request, please open an issue to discuss your idea.

**Please don't submit pull requests containing LLM-generated code.** I want to keep ArcadeMaker entirely AI-code-free, and I won't approve PRs that include AI-generated code.

This isn't because I don't recognize how much AI is changing the software engineering world. I know it can be an incredibly powerful tool that boosts developers' productivity, and I have nothing against people who choose to use it.

It's simply a personal choice. I enjoy writing code, figuring things out, and solving problems myself. That's a big part of why I started this project in the first place, and I want to preserve that experience.

I'd like ArcadeMaker to remain a somewhat retro project, not just in its design and inspiration, but also in the way it's developed. I want the code to be written by people who genuinely enjoy working on it, one line at a time.

I hope contributors will respect this philosophy. Human-written contributions are very welcome!

Feel free to ask any question you have at any time :)

---

# License

This project is licensed under the MIT License.  
See the LICENSE file for details.

---

# Note About This README and AI Usage

I used GPT to help write this README file.

As mentioned in the contributing section at this README, this project contains almost 0% AI‑generated code or architecture. The only exception is that I used Claude to write the Separating Axis Theorem formulas for collision detection, because that math is a bit too heavy for me. Other than that, everything — the engine, the IDE, the language, the architecture — is hand‑written.

Not because there’s anything wrong with using AI as a programming tool. I know it’s a huge part of the future of software development.  
It’s just that I built this project for fun and for the challenge, and personally I enjoy writing the code myself rather than having a machine do it for me.

In the era of AI and its growing power, I still believe a complete version of this project could be genuinely useful. ArcadeMaker is a beginner‑friendly engine, and people will always need to understand how code works, even if they eventually stop writing every line by hand. The only real way to learn that is by actually writing code.  
And beyond learning, this engine can also be a great tool for anyone who simply wants to make games for fun, by themselves, without relying on AI to do all the work.

<img width="320" height="147" alt="dungif" src="https://github.com/user-attachments/assets/eb9c8ebc-718a-497b-83b6-7a0414ef6e67" />
<img width="1599" height="868" alt="dungeon room" src="https://github.com/user-attachments/assets/6c2a3cee-5252-4cb7-9bdf-22dabffd1697" />
<img width="1599" height="868" alt="dungeon open chest" src="https://github.com/user-attachments/assets/275b3142-dbcc-41dc-ace8-a509fd229ff2" />

