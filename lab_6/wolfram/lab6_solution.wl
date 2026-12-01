(* ========================================================================= *)
(* Laboratory Work No. 6: Hash Functions & Digital Signatures                *)
(* Student: Vitalie Vasilean | Group: FAF-241 | Order number k = 26          *)
(* Formula: i = Mod[26, 24] + 1 = 3 -> Task 2: MD2 (RSA), Task 3: MD5 (ElGamal) *)
(* ========================================================================= *)

(* 1. Load Lab 2 recovered plaintext message m (Variant 23) *)
m = "Friedman did some genetics work for him, but, because he was handy with a camera, he helped the cryptologists who were looking for Bacon's cipher signatures in Shakespeare by making photographic enlargements of the Elizabethan printing that figured in the work. The Department of Ciphers of the Riverbank Laboratories consisted of 14 or 15 high-school and college graduates who assigned the individual letters in these Elizabethan texts to one or the other of two fonts of type as part of the Baconian search. Fabyan gave them their living plus a salary of about $50 a month. The staff was fed and housed in Engledew and Hoover Cottages, the cipher laboratories taking up the first floor of Engledew. The young woman who collated the work of many of the other staff members was Elizebeth Smith. She had been born August 26, 1892, in Huntington, Indiana, the youngest of the nine children of John M. Smith, a dairyman, banker, and county Republican committeeman, and his wife, Sopha, who spelled her daughter's Christian name with an e instead of an a in the middle because she was not going to have anyone calling her child \"Eliza.\" After completing high school in Huntington, Elizebeth attended Wooster College briefly but was graduated from Hillsdale College in Michigan where she had majored in English. While working at the Newberry Library in Chicago, she was recruited by Fabyan and began work there in 1916. Neither she nor Friedman had given any particular previous thought to cryptology, but they began to get personally interested in the work. It is yet another of the ironies of cryptologic history that the interest of two foremost cryptologists was aroused by a false doctrine—a doctrine, moreover, against which they later were to wage a lifetime battle. For at table at the Riverbank cottages they heard gaudy tales of lusty Elizabethan life, of the not-so-Virgin Queen, of courtiers' intrigues and the secret histories of the great names of English history—all actually invalid decipherments of Shakespeare's plays tending to prove that Bacon had written them, related by the gentle, upright, but self-deluded woman who had \"deciphered\" them, Mrs. Elizabeth Wells Gallup. These stories stirred Friedman's dormant interest; he began to do some of the cryptology, and inevitably its puissant magic seeped like the fume of poppies into his mind and spirit and intoxicated him. \"When it came to the cryptology,\" he recalled years later, \"something in me found an outlet.\" An understatement. He soon found himself head of the Department of Ciphers as well as the Department of Genetics at Riverbank. The attraction he felt for cryptology was reinforced by the attraction he felt for a cryptologist: the quick-witted and sprightly Miss Smith. In May of 1917 they were married and started the most famous husband-and-wife team in the history of cryptology. America had declared war a month before, and Riverbank, which had the only going cryptologic concern in the country, began getting, on an informal basis, cryptograms for solution from various government bureaus. Probably the most important were messages to and from a ring of 125 Hindus who, with German aid, were taking advantage of England's preoccupation in Europe to strike for Indian independence. The intercepts were given to Friedman for solution, and he quickly solved the number cipher used in cablegrams to Berlin. The letters of the plaintext and of the key word were transformed into digits by means of a 4 X 7 checkerboard with a normal alphabet; the key digits were then added to those of the plaintext to form the ciphertext. One key was LAMP. Each agent had his own key, but Friedman had no trouble in solving them. Nor was he stumped by a system usually regarded by amateurs as the ne plus ultra of cryptographic security: a book cipher.";

(* 2. Student index calculation *)
kStudent = 26;
iAlgo = Mod[kStudent, 24] + 1; (* Result: 3 *)
Print["Selected algorithm index i = ", iAlgo];

(* ========================================================================= *)
(* TASK 2: RSA DIGITAL SIGNATURE (>= 3072 bits) WITH MD2                     *)
(* ========================================================================= *)
(* Compute MD2 hash in Wolfram Mathematica and convert to decimal integer *)
hMD2Hex = Hash[m, "MD2", "HexString"];
hMD2 = FromDigits[hMD2Hex, 16];
(* Expected MD2 hex: 28149a10f6482f9954f4d32c5e9f4499 *)
(* Expected MD2 dec: 53276090603517473908959010049983726745 *)

(* Key generation: two 1536-bit primes -> n >= 3072 bits *)
(* Fresh interactive generation in Mathematica: *)
(* pRSA = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}]; *)
(* qRSA = RandomPrime[{2^1535 + 2^1534, 2^1536 - 1}]; *)
pRSA = 2158945173455319231236815409388467246691013049773931747828193418667660734165730044346464893008929360693278111022522895617382840025084292014498254192909416201210778561015531693140725462217752200252549575620449524260355461551656552629601462877937139186916670529060509761516919324381733384664617547491350370356170259307214154712433597563380344906896433459977400854219661022938174915874700313873527513937595045633377012162739772970572780498717218670184040982206855937;
qRSA = 1901965088081456800386129363087730742639773691279733142685630848194964413946910863112629308551462248812197240070099931217798282750903980205431885881552056362137890210212016157297149201912984610945681692770728682755091692390930387637861671913410185193917969185103050990707882958786254133000238102510361977399320338827276241610914255294121341362317599010468597089375779409092651047070806479856534611880364090781311421750992665367289577194771007437468360467652899033;
nRSA = pRSA * qRSA;
nBits = Length[IntegerDigits[nRSA, 2]];
Print["RSA modulus n bit length = ", nBits]; (* >= 3072 *)
phiRSA = (pRSA - 1) * (qRSA - 1);
eRSA = 65537; (* GCD[eRSA, phiRSA] == 1 *)
dRSA = ModularInverse[eRSA, phiRSA];

(* Signing: S = hMD2^d mod n *)
S = PowerMod[hMD2, dRSA, nRSA];
(* Verification: hPrime = S^e mod n == Mod[hMD2, n] *)
hPrime = PowerMod[S, eRSA, nRSA];
rsaValid = (hPrime === Mod[hMD2, nRSA]);
Print["RSA Signature Valid? ", rsaValid];

(* ========================================================================= *)
(* TASK 3: ELGAMAL DIGITAL SIGNATURE (2048-bit p, g = 2) WITH MD5            *)
(* ========================================================================= *)
hMD5Hex = Hash[m, "MD5", "HexString"];
hMD5 = FromDigits[hMD5Hex, 16];
(* Expected MD5 hex: 864a6a2b973a4fc16d608ac0c21a4ceb *)
(* Expected MD5 dec: 178502934791742010219668816442838109419 *)

pElGamal = 32317006071311007300153513477825163362488057133489075174588434139269806834136210002792056362640164685458556357935330816928829023080573472625273554742461245741026202527916572972862706300325263428213145766931414223654220941111348629991657478268034230553086349050635557712219187890332729569696129743856241741236237225197346402691855797767976823014625397933058015226858730761197532436467475855460715043896844940366130497697812854295958659597567051283852132784468522925504568272879113720098931873959143374175837826000278034973198552060607533234122603254684088120031105907484281003994966956119696956248629032338072839127039;
gElGamal = 2;
Print["ElGamal prime p bit length = ", Length[IntegerDigits[pElGamal, 2]]];

(* Secret key x and public key y = g^x mod p *)
(* Fresh interactive generation: x = RandomInteger[{2, pElGamal - 2}]; *)
xElGamal = 17050914769674262806591606973994927856476117953534925728741914726013992405555166386806518073134145157242877873258567047650000221348399138985184592035806681892635441357359698988946008793814244936822721799551359508300043665388702707736552537950903388338573906468994585934926354773007913263189976574357219952916745810024663461757625890118762323390242148719923542778312068468568686909118272940123626072725247333552639041506424519196850870192824877912235690121437639350270967198695209611699186519835778539236667279169239517941301315174552832404800313344144313442720027505953415002538468222198620673990885225327415838427571;
yElGamal = PowerMod[gElGamal, xElGamal, pElGamal];

(* Ephemeral key k coprime to p - 1 *)
(* Fresh interactive generation: While[GCD[k = RandomInteger[{2, pElGamal - 2}], pElGamal - 1] != 1]; *)
kElGamal = 27629002588297175210738251393809122879896163292400046505945581413788408696914836076581891493051287480629225824767928394234543852034037362652485272217421181747953014290374303259709212476669820002858695352186309493452591176788942145350033104538485073424794996733061455457228362740828594809433163435270381272384019236129547642382690463938156181739534028682310372868175974798407428371984113051892169610577854120111444576941104158265336006849214902224620385311003988271220245422838168890748218204318051034341755084803174723619903949923685715699599759113045681386217033464594169545099868367559098579338725038012600406844149;
rElGamal = PowerMod[gElGamal, kElGamal, pElGamal];
kInv = ModularInverse[kElGamal, pElGamal - 1];
sElGamal = Mod[(hMD5 - xElGamal * rElGamal) * kInv, pElGamal - 1];

(* Verification: g^h mod p == (y^r * r^s) mod p *)
lhs = PowerMod[gElGamal, hMD5, pElGamal];
rhs = Mod[PowerMod[yElGamal, rElGamal, pElGamal] * PowerMod[rElGamal, sElGamal, pElGamal], pElGamal];
elGamalValid = (0 < rElGamal < pElGamal) && (0 < sElGamal < pElGamal - 1) && (lhs === rhs);
Print["ElGamal Signature Valid? ", elGamalValid];
