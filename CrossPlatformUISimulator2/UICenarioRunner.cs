using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator2
{
    public class UICenarioRunner
    {
        public static void Run()
        {
            Console.WriteLine("Builder + Prototype. Интеграция\n");

            var widgetFactory = new StandardWidgetFactory();
            var builder = new DialogBuilder(widgetFactory);

            var errorDirector = new ErrorDialogDirector();
            IDialog errorDialog = errorDirector.Construct(builder);
            Console.WriteLine("Оригинальный диалог ошибки:");
            errorDialog.Show();

            Console.WriteLine("\nКлонирование диалога ошибки");
            IDialog clonedError = errorDialog.Clone();
            Console.WriteLine("Клонированный диалог (до изменений):");
            clonedError.Show();

            Console.WriteLine("\nИзменение клона (меняем текст кнопки)");
            var newBuilder = new DialogBuilder(widgetFactory);
            newBuilder.SetTitle(clonedError.Title)
                      .ConfigureTheme(clonedError.Theme);
            if (clonedError.Icon != null) newBuilder.SetIcon(clonedError.Icon);
            foreach (var btn in clonedError.Buttons)
            {
                if (btn is ButtonWidget bw)
                {
                    var newConfig = bw.Config.Clone();
                    newConfig.Text = newConfig.Text + " (изменено)";
                    newBuilder.AddButton(newConfig);
                }
                else
                {
                    newBuilder.AddCustomWidget(btn.Clone());
                }
            }
            foreach (var cust in clonedError.CustomWidgets) newBuilder.AddCustomWidget(cust.Clone());
            IDialog modifiedClone = newBuilder.Build();

            Console.WriteLine("Изменённый клон:");
            modifiedClone.Show();

            Console.WriteLine("\nОригинальный диалог ошибки не изменился:");
            errorDialog.Show();

            Console.WriteLine("\nМассовое создание: клонирование против фабрики");
            var factory = new StandardWidgetFactory();
            StandardWidgetFactory.CreationCount = 0;
            var baseBuilder = new DialogBuilder(factory);
            var director = new MultiChoiceDialogDirector();
            IDialog prototype = director.Construct(baseBuilder);

            int iterations = 10;
            for (int i = 0; i < iterations; i++)
            {
                var clone = prototype.Clone();
                if (clone is Dialog dlg)
                {
                    var newBld = new DialogBuilder(factory);
                    newBld.SetTitle(dlg.Title + " #" + i)
                          .ConfigureTheme(dlg.Theme);
                    if (dlg.Icon != null) newBld.SetIcon(dlg.Icon);
                    foreach (var btn in dlg.Buttons) newBld.AddButton((btn as ButtonWidget)!.Config);
                    foreach (var cust in dlg.CustomWidgets) newBld.AddCustomWidget(cust);
                    var final = newBld.Build();
                }
            }
            int factoryCallsAfterClones = StandardWidgetFactory.CreationCount;
            Console.WriteLine($"Вызовов фабричных методов после создания {iterations} клонов: {factoryCallsAfterClones}");

            StandardWidgetFactory.CreationCount = 0;
            for (int i = 0; i < iterations; i++)
            {
                var freshBuilder = new DialogBuilder(factory);
                var freshDialog = director.Construct(freshBuilder);
                if (freshDialog is Dialog dlg)
                {
                    var newBld = new DialogBuilder(factory);
                    newBld.SetTitle(dlg.Title + " #" + i)
                          .ConfigureTheme(dlg.Theme);
                    if (dlg.Icon != null) newBld.SetIcon(dlg.Icon);
                    foreach (var btn in dlg.Buttons) newBld.AddButton((btn as ButtonWidget)!.Config);
                    foreach (var cust in dlg.CustomWidgets) newBld.AddCustomWidget(cust);
                    var final = newBld.Build();
                }
            }
            int factoryCallsWithoutClone = StandardWidgetFactory.CreationCount;
            Console.WriteLine($"Вызовов фабричных методов без клонирования: {factoryCallsWithoutClone}");

            double savings = (1 - (double)factoryCallsAfterClones / factoryCallsWithoutClone) * 100;
            Console.WriteLine($"Прототип сократил вызовы фабрик на {savings:F0}% (цель >=40%)");
        }
    }
}