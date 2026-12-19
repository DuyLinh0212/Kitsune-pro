SET statement_timeout = 0;
SET lock_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;

--
-- Name: Comments Comments_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamAttempts ExamAttempts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamQuestions ExamQuestions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamQuestions"
    ADD CONSTRAINT "ExamQuestions_pkey" PRIMARY KEY ("Id");


--
-- Name: Exams Exams_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Exams"
    ADD CONSTRAINT "Exams_pkey" PRIMARY KEY ("Id");


--
-- Name: GrammarExamples GrammarExamples_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarExamples"
    ADD CONSTRAINT "GrammarExamples_pkey" PRIMARY KEY ("Id");


--
-- Name: GrammarPoints GrammarPoints_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarPoints"
    ADD CONSTRAINT "GrammarPoints_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiBookmarks KanjiBookmarks_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "KanjiBookmarks_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiComponents KanjiComponents_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "KanjiComponents_pkey" PRIMARY KEY ("VocabularyId", "KanjiId");


--
-- Name: KanjiStructures KanjiStructures_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "KanjiStructures_pkey" PRIMARY KEY ("ParentKanjiId", "ChildKanjiId");


--
-- Name: Kanji Kanji_Character_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "Kanji_Character_key" UNIQUE ("Character");


--
-- Name: Kanji Kanji_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "Kanji_pkey" PRIMARY KEY ("Id");


--
-- Name: KnowledgeSkills KnowledgeSkills_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KnowledgeSkills"
    ADD CONSTRAINT "KnowledgeSkills_pkey" PRIMARY KEY ("Code");


--
-- Name: Languages Languages_LanguageCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Languages"
    ADD CONSTRAINT "Languages_LanguageCode_key" UNIQUE ("LanguageCode");


--
-- Name: Languages Languages_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Languages"
    ADD CONSTRAINT "Languages_pkey" PRIMARY KEY ("Id");


--
-- Name: LearningEvidence LearningEvidence_UserId_SessionKey_SkillCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_UserId_SessionKey_SkillCode_key" UNIQUE ("UserId", "SessionKey", "SkillCode");


--
-- Name: LearningEvidence LearningEvidence_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_pkey" PRIMARY KEY ("Id");


--
-- Name: LearningStat LearningStat_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "LearningStat_pkey" PRIMARY KEY ("Id");


--
-- Name: LessonItems LessonItems_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_pkey" PRIMARY KEY ("Id");


--
-- Name: Lessons Lessons_TopicId_OrderIndex_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_TopicId_OrderIndex_key" UNIQUE ("TopicId", "OrderIndex");


--
-- Name: Lessons Lessons_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_pkey" PRIMARY KEY ("Id");


--
-- Name: MinigameSessions MinigameSessions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MinigameSessions"
    ADD CONSTRAINT "MinigameSessions_pkey" PRIMARY KEY ("Id");


--
-- Name: Notification Notification_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Notification"
    ADD CONSTRAINT "Notification_pkey" PRIMARY KEY ("Id");


--
-- Name: OtpCodes OtpCodes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OtpCodes"
    ADD CONSTRAINT "OtpCodes_pkey" PRIMARY KEY ("Id");


--
-- Name: PostComments PostComments_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_pkey" PRIMARY KEY ("Id");


--
-- Name: Posts Posts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "Posts_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizAttempts QuizAttempts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "QuizAttempts_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizModes QuizModes_ModeCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizModes"
    ADD CONSTRAINT "QuizModes_ModeCode_key" UNIQUE ("ModeCode");


--
-- Name: QuizModes QuizModes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizModes"
    ADD CONSTRAINT "QuizModes_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizQuestions QuizQuestions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizQuestions"
    ADD CONSTRAINT "QuizQuestions_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizSources QuizSources_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizSources"
    ADD CONSTRAINT "QuizSources_pkey" PRIMARY KEY ("Id");


--
-- Name: Quizzes Quizzes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "Quizzes_pkey" PRIMARY KEY ("Id");


--
-- Name: Radical Radical_RadicalCharacter_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Radical"
    ADD CONSTRAINT "Radical_RadicalCharacter_key" UNIQUE ("RadicalCharacter");


--
-- Name: Radical Radical_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Radical"
    ADD CONSTRAINT "Radical_pkey" PRIMARY KEY ("Id");


--
-- Name: Role Role_RoleName_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_RoleName_key" UNIQUE ("RoleName");


--
-- Name: Role Role_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_pkey" PRIMARY KEY ("Id");


--
-- Name: SRSCards SRSCards_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "SRSCards_pkey" PRIMARY KEY ("Id");


--
-- Name: SRSReviewLogs SRSReviewLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSReviewLogs"
    ADD CONSTRAINT "SRSReviewLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: SrsCardLessons SrsCardLessons_UserId_LessonItemId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_UserId_LessonItemId_key" UNIQUE ("UserId", "LessonItemId");


--
-- Name: SrsCardLessons SrsCardLessons_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_pkey" PRIMARY KEY ("Id");


--
-- Name: SystemExceptionLogs SystemExceptionLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SystemExceptionLogs"
    ADD CONSTRAINT "SystemExceptionLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: Topics Topics_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Topics"
    ADD CONSTRAINT "Topics_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiBookmarks UQ_KanjiBookmark; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "UQ_KanjiBookmark" UNIQUE ("UserId", "KanjiId");


--
-- Name: LearningStat UQ_LearningStat_User_Date; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "UQ_LearningStat_User_Date" UNIQUE ("UserId", "Date");


--
-- Name: SRSCards UQ_SRS_User_Kanji; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "UQ_SRS_User_Kanji" UNIQUE ("UserId", "KanjiId");


--
-- Name: SRSCards UQ_SRS_User_Vocab; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "UQ_SRS_User_Vocab" UNIQUE ("UserId", "VocabularyId");


--
-- Name: VocabularyBookmarks UQ_VocabBookmark; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "UQ_VocabBookmark" UNIQUE ("UserId", "VocabularyId");


--
-- Name: UserActivityLogs UserActivityLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserActivityLogs"
    ADD CONSTRAINT "UserActivityLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: UserLessonProgress UserLessonProgress_UserId_LessonId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_UserId_LessonId_key" UNIQUE ("UserId", "LessonId");


--
-- Name: UserLessonProgress UserLessonProgress_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_pkey" PRIMARY KEY ("Id");


--
-- Name: UserQuizStats UserQuizStats_UserId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "UserQuizStats_UserId_key" UNIQUE ("UserId");


--
-- Name: UserQuizStats UserQuizStats_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "UserQuizStats_pkey" PRIMARY KEY ("Id");


--
-- Name: User_Role User_Role_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "User_Role_pkey" PRIMARY KEY ("UserId", "RoleId");


--
-- Name: Users Users_Email_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_Email_key" UNIQUE ("Email");


--
-- Name: Users Users_Username_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_Username_key" UNIQUE ("Username");


--
-- Name: Users Users_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_pkey" PRIMARY KEY ("Id");


--
-- Name: Vocabularies Vocabularies_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "Vocabularies_pkey" PRIMARY KEY ("Id");


--
-- Name: VocabularyBookmarks VocabularyBookmarks_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "VocabularyBookmarks_pkey" PRIMARY KEY ("Id");


--
-- Name: VocabularyFolder VocabularyFolder_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyFolder"
    ADD CONSTRAINT "VocabularyFolder_pkey" PRIMARY KEY ("Id");


--
-- Name: IX_QuizAttempts_Leaderboard; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_QuizAttempts_Leaderboard" ON public."QuizAttempts" USING btree ("QuizId", "AccuracyPercentage" DESC, "TimeSpentInSeconds");


--
-- Name: IX_QuizQuestions_OptionsJson; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_QuizQuestions_OptionsJson" ON public."QuizQuestions" USING gin ("OptionsJson");


--
-- Name: IX_Vocabularies_SpecificData; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Vocabularies_SpecificData" ON public."Vocabularies" USING gin ("SpecificData");


--
-- Name: idx_comments_kanji; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_comments_kanji ON public."Comments" USING btree ("KanjiId");


--
-- Name: idx_comments_vocabulary; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_comments_vocabulary ON public."Comments" USING btree ("VocabularyId");


--
-- Name: idx_exam_attempt_answers_attempt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempt_answers_attempt ON public."ExamAttemptAnswers" USING btree ("AttemptId");


--
-- Name: idx_exam_attempts_exam; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempts_exam ON public."ExamAttempts" USING btree ("ExamId");


--
-- Name: idx_exam_attempts_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempts_user ON public."ExamAttempts" USING btree ("UserId");


--
-- Name: idx_exam_questions_exam; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_questions_exam ON public."ExamQuestions" USING btree ("ExamId");


--
-- Name: idx_exams_creator; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exams_creator ON public."Exams" USING btree ("CreatorId");


--
-- Name: idx_exams_public; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exams_public ON public."Exams" USING btree ("IsPublic", "IsDeleted");


--
-- Name: idx_grammar_examples_grammar; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_examples_grammar ON public."GrammarExamples" USING btree ("GrammarId");


--
-- Name: idx_grammar_points_deleted; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_points_deleted ON public."GrammarPoints" USING btree ("IsDeleted");


--
-- Name: idx_grammar_points_jlpt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_points_jlpt ON public."GrammarPoints" USING btree ("JlptLevel");


--
-- Name: idx_learning_evidence_attempt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_attempt ON public."LearningEvidence" USING btree ("SourceAttemptId") WHERE ("SourceAttemptId" IS NOT NULL);


--
-- Name: idx_learning_evidence_user_skill; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_user_skill ON public."LearningEvidence" USING btree ("UserId", "SkillCode", "OccurredAt" DESC);


--
-- Name: idx_learning_evidence_user_time; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_user_time ON public."LearningEvidence" USING btree ("UserId", "OccurredAt" DESC);


--
-- Name: idx_lesson_items_lesson; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_lesson_items_lesson ON public."LessonItems" USING btree ("LessonId", "OrderIndex");


--
-- Name: idx_lessons_topic; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_lessons_topic ON public."Lessons" USING btree ("TopicId", "OrderIndex");


--
-- Name: idx_minigame_sessions_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_minigame_sessions_user ON public."MinigameSessions" USING btree ("UserId", "CreatedAt" DESC);


--
-- Name: idx_progress_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_progress_user ON public."UserLessonProgress" USING btree ("UserId", "LessonId");


--
-- Name: idx_srs_card_lessons_lesson_item; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_srs_card_lessons_lesson_item ON public."SrsCardLessons" USING btree ("LessonItemId");


--
-- Name: uq_lesson_items_kanji; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX uq_lesson_items_kanji ON public."LessonItems" USING btree ("LessonId", "KanjiId") WHERE ("KanjiId" IS NOT NULL);


--
-- Name: uq_lesson_items_vocabulary; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX uq_lesson_items_vocabulary ON public."LessonItems" USING btree ("LessonId", "VocabularyId") WHERE ("VocabularyId" IS NOT NULL);


--
-- Name: LessonItems sync_learned_folder_lesson_progress_after_import; Type: TRIGGER; Schema: public; Owner: -
--

CREATE TRIGGER sync_learned_folder_lesson_progress_after_import AFTER INSERT OR UPDATE OF "LessonId", "SourceFolderId" ON public."LessonItems" FOR EACH ROW EXECUTE FUNCTION public.sync_learned_folder_lesson_progress();


--
-- Name: Comments Comments_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE CASCADE;


--
-- Name: Comments Comments_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_AttemptId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_AttemptId_fkey" FOREIGN KEY ("AttemptId") REFERENCES public."ExamAttempts"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_QuestionId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_QuestionId_fkey" FOREIGN KEY ("QuestionId") REFERENCES public."ExamQuestions"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttempts ExamAttempts_ExamId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_ExamId_fkey" FOREIGN KEY ("ExamId") REFERENCES public."Exams"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttempts ExamAttempts_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: ExamQuestions ExamQuestions_ExamId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamQuestions"
    ADD CONSTRAINT "ExamQuestions_ExamId_fkey" FOREIGN KEY ("ExamId") REFERENCES public."Exams"("Id") ON DELETE CASCADE;


--
-- Name: Exams Exams_CreatorId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Exams"
    ADD CONSTRAINT "Exams_CreatorId_fkey" FOREIGN KEY ("CreatorId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: UserActivityLogs FK_ActivityLogs_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserActivityLogs"
    ADD CONSTRAINT "FK_ActivityLogs_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Comments FK_Comments_Posts; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "FK_Comments_Posts" FOREIGN KEY ("PostId") REFERENCES public."Posts"("Id") ON DELETE CASCADE;


--
-- Name: Comments FK_Comments_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "FK_Comments_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: SystemExceptionLogs FK_ExceptionLogs_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SystemExceptionLogs"
    ADD CONSTRAINT "FK_ExceptionLogs_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE SET NULL;


--
-- Name: KanjiBookmarks FK_KanjiBookmark_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "FK_KanjiBookmark_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE CASCADE;


--
-- Name: KanjiBookmarks FK_KanjiBookmark_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "FK_KanjiBookmark_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: KanjiComponents FK_KanjiComp_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "FK_KanjiComp_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: KanjiComponents FK_KanjiComp_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "FK_KanjiComp_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: KanjiStructures FK_KanjiStruct_Child; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "FK_KanjiStruct_Child" FOREIGN KEY ("ChildKanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: KanjiStructures FK_KanjiStruct_Parent; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "FK_KanjiStruct_Parent" FOREIGN KEY ("ParentKanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: Kanji FK_Kanji_Radical; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "FK_Kanji_Radical" FOREIGN KEY ("RadicalId") REFERENCES public."Radical"("Id") ON DELETE SET NULL;


--
-- Name: LearningStat FK_LearningStat_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "FK_LearningStat_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Notification FK_Notification_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Notification"
    ADD CONSTRAINT "FK_Notification_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: OtpCodes FK_OtpCodes_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OtpCodes"
    ADD CONSTRAINT "FK_OtpCodes_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Posts FK_Posts_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "FK_Posts_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: QuizAttempts FK_QuizAttempts_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "FK_QuizAttempts_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: QuizAttempts FK_QuizAttempts_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "FK_QuizAttempts_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: QuizQuestions FK_QuizQuestions_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizQuestions"
    ADD CONSTRAINT "FK_QuizQuestions_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: QuizSources FK_QuizSources_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizSources"
    ADD CONSTRAINT "FK_QuizSources_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: Quizzes FK_Quizzes_Modes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "FK_Quizzes_Modes" FOREIGN KEY ("QuizModeId") REFERENCES public."QuizModes"("Id");


--
-- Name: Quizzes FK_Quizzes_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "FK_Quizzes_Users" FOREIGN KEY ("CreatorId") REFERENCES public."Users"("Id");


--
-- Name: SRSCards FK_SRSCards_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE SET NULL;


--
-- Name: SRSCards FK_SRSCards_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: SRSCards FK_SRSCards_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE SET NULL;


--
-- Name: SRSReviewLogs FK_SRSLogs_Cards; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSReviewLogs"
    ADD CONSTRAINT "FK_SRSLogs_Cards" FOREIGN KEY ("CardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: UserQuizStats FK_UserQuizStats_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "FK_UserQuizStats_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: User_Role FK_UserRole_Role; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "FK_UserRole_Role" FOREIGN KEY ("RoleId") REFERENCES public."Role"("Id") ON DELETE CASCADE;


--
-- Name: User_Role FK_UserRole_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "FK_UserRole_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: VocabularyBookmarks FK_VocabBookmark_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "FK_VocabBookmark_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: VocabularyBookmarks FK_VocabBookmark_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "FK_VocabBookmark_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: VocabularyFolder FK_VocabFolder_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyFolder"
    ADD CONSTRAINT "FK_VocabFolder_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Vocabularies FK_Vocabularies_Folder; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "FK_Vocabularies_Folder" FOREIGN KEY ("FolderId") REFERENCES public."VocabularyFolder"("Id") ON DELETE CASCADE;


--
-- Name: Vocabularies FK_Vocabularies_Languages; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "FK_Vocabularies_Languages" FOREIGN KEY ("LanguageId") REFERENCES public."Languages"("Id");


--
-- Name: GrammarExamples GrammarExamples_GrammarId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarExamples"
    ADD CONSTRAINT "GrammarExamples_GrammarId_fkey" FOREIGN KEY ("GrammarId") REFERENCES public."GrammarPoints"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE SET NULL;


--
-- Name: LearningEvidence LearningEvidence_SkillCode_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SkillCode_fkey" FOREIGN KEY ("SkillCode") REFERENCES public."KnowledgeSkills"("Code") ON DELETE RESTRICT;


--
-- Name: LearningEvidence LearningEvidence_SourceAttemptId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceAttemptId_fkey" FOREIGN KEY ("SourceAttemptId") REFERENCES public."ExamAttempts"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_SourceCardId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceCardId_fkey" FOREIGN KEY ("SourceCardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_SourceQuestionId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceQuestionId_fkey" FOREIGN KEY ("SourceQuestionId") REFERENCES public."ExamQuestions"("Id") ON DELETE SET NULL;


--
-- Name: LearningEvidence LearningEvidence_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE SET NULL;


--
-- Name: LessonItems LessonItems_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE RESTRICT;


--
-- Name: LessonItems LessonItems_LessonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_LessonId_fkey" FOREIGN KEY ("LessonId") REFERENCES public."Lessons"("Id") ON DELETE CASCADE;


--
-- Name: LessonItems LessonItems_SourceFolderId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_SourceFolderId_fkey" FOREIGN KEY ("SourceFolderId") REFERENCES public."VocabularyFolder"("Id") ON DELETE SET NULL;


--
-- Name: LessonItems LessonItems_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE RESTRICT;


--
-- Name: Lessons Lessons_TopicId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_TopicId_fkey" FOREIGN KEY ("TopicId") REFERENCES public."Topics"("Id") ON DELETE CASCADE;


--
-- Name: MinigameSessions MinigameSessions_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MinigameSessions"
    ADD CONSTRAINT "MinigameSessions_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_ParentCommentId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_ParentCommentId_fkey" FOREIGN KEY ("ParentCommentId") REFERENCES public."PostComments"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_PostId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_PostId_fkey" FOREIGN KEY ("PostId") REFERENCES public."Posts"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Posts Posts_QuizId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "Posts_QuizId_fkey" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id");


--
-- Name: SrsCardLessons SrsCardLessons_CardId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_CardId_fkey" FOREIGN KEY ("CardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: SrsCardLessons SrsCardLessons_LessonItemId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_LessonItemId_fkey" FOREIGN KEY ("LessonItemId") REFERENCES public."LessonItems"("Id") ON DELETE CASCADE;


--
-- Name: SrsCardLessons SrsCardLessons_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Topics Topics_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Topics"
    ADD CONSTRAINT "Topics_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("Id") ON DELETE SET NULL;


--
-- Name: UserLessonProgress UserLessonProgress_LastItemId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_LastItemId_fkey" FOREIGN KEY ("LastItemId") REFERENCES public."LessonItems"("Id") ON DELETE SET NULL;


--
-- Name: UserLessonProgress UserLessonProgress_LessonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_LessonId_fkey" FOREIGN KEY ("LessonId") REFERENCES public."Lessons"("Id") ON DELETE CASCADE;


--
-- Name: UserLessonProgress UserLessonProgress_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


