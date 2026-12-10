#include "CVariant.cxx"
#include <QObject>
#include <QApplication>
#include <QLayout>
#include <QWidget>
#include <QMainWindow>
#include <QAbstractButton>
#include <QPushButton>
#include <QFrame>
#include <QLabel>
#include <QLineEdit>
#include <QItemSelectionModel>
#include <QAbstractItemModel>
#include <QAbstractItemView>
#include <QTreeView>
#include <QGroupBox>
#include <QBoxLayout>
#include <QVBoxLayout>
#include <QHBoxLayout>
#include <QGridLayout>
#include <QFormLayout>
#include "QcAbstractItemModel.hxx"
#include "QcSignalRouter.hxx"
#include "QcSynchronizationContext.hxx"
extern "C" void QcInvoke(int methodId, QObject *target, CVariant *returnValue, CVariant *parameters)
{
    switch (methodId)
    {
    case 0:
        dynamic_cast<QAbstractButton *>(target)->setText(static_cast<QString>(parameters[0]));
        return;
    case 1:
        *returnValue = dynamic_cast<QAbstractButton *>(target)->text();
        return;
    case 2:
        *returnValue = CVariant::FromCustomType(dynamic_cast<QAbstractItemView *>(target)->currentIndex());
        return;
    case 3:
        *returnValue = dynamic_cast<QAbstractItemView *>(target)->model();
        return;
    case 4:
        *returnValue = dynamic_cast<QAbstractItemView *>(target)->selectionModel();
        return;
    case 5:
        dynamic_cast<QAbstractItemView *>(target)->setCurrentIndex(parameters[0].ToCustomType<CModelIndex>());
        return;
    case 6:
        dynamic_cast<QAbstractItemView *>(target)->setModel(dynamic_cast<QAbstractItemModel *>(static_cast<QObject *>(parameters[0])));
        return;
    case 7:
        *returnValue = new QApplication(*static_cast<int *>(static_cast<void *>(parameters[0])), static_cast<char **>(static_cast<void *>(parameters[1])));
        return;
    case 8:
        *returnValue = dynamic_cast<QApplication *>(target)->exec();
        return;
    case 9:
        dynamic_cast<QApplication *>(target)->exit(static_cast<qint32>(parameters[0]));
        return;
    case 10:
        *returnValue = dynamic_cast<QApplication *>(target)->quitOnLastWindowClosed();
        return;
    case 11:
        dynamic_cast<QApplication *>(target)->sendPostedEvents(static_cast<QObject *>(parameters[0]), static_cast<qint32>(parameters[1]));
        return;
    case 12:
        dynamic_cast<QApplication *>(target)->setQuitOnLastWindowClosed(static_cast<bool>(parameters[0]));
        return;
    case 13:
        dynamic_cast<QBoxLayout *>(target)->addLayout(dynamic_cast<QLayout *>(static_cast<QObject *>(parameters[0])), static_cast<qint32>(parameters[1]));
        return;
    case 14:
        dynamic_cast<QBoxLayout *>(target)->addStretch(static_cast<qint32>(parameters[0]));
        return;
    case 15:
        dynamic_cast<QBoxLayout *>(target)->addWidget(dynamic_cast<QWidget *>(static_cast<QObject *>(parameters[0])), static_cast<qint32>(parameters[1]), static_cast<Qt::AlignmentFlag>(static_cast<qint64>(parameters[2])));
        return;
    case 16:
        *returnValue = new QcAbstractItemModel(static_cast<void*>(parameters[0]), static_cast<void*>(parameters[1]));
        return;
    case 17:
        dynamic_cast<QcAbstractItemModel *>(target)->beginInsertRows(parameters[0].ToCustomType<CModelIndex>(), static_cast<qint32>(parameters[1]), static_cast<qint32>(parameters[2]));
        return;
    case 18:
        dynamic_cast<QcAbstractItemModel *>(target)->beginMoveRows(parameters[0].ToCustomType<CModelIndex>(), static_cast<qint32>(parameters[1]), static_cast<qint32>(parameters[2]), parameters[3].ToCustomType<CModelIndex>(), static_cast<qint32>(parameters[4]));
        return;
    case 19:
        dynamic_cast<QcAbstractItemModel *>(target)->beginRemoveRows(parameters[0].ToCustomType<CModelIndex>(), static_cast<qint32>(parameters[1]), static_cast<qint32>(parameters[2]));
        return;
    case 20:
        dynamic_cast<QcAbstractItemModel *>(target)->beginResetModel();
        return;
    case 21:
        dynamic_cast<QcAbstractItemModel *>(target)->dataChanged(parameters[0].ToCustomType<CModelIndex>(), parameters[1].ToCustomType<CModelIndex>());
        return;
    case 22:
        dynamic_cast<QcAbstractItemModel *>(target)->endInsertRows();
        return;
    case 23:
        dynamic_cast<QcAbstractItemModel *>(target)->endMoveRows();
        return;
    case 24:
        dynamic_cast<QcAbstractItemModel *>(target)->endRemoveRows();
        return;
    case 25:
        dynamic_cast<QcAbstractItemModel *>(target)->endResetModel();
        return;
    case 26:
        *returnValue = dynamic_cast<QcAbstractItemModel *>(target)->managedHandle();
        return;
    case 27:
        *returnValue = new QcSignalRouter(reinterpret_cast<void (*)(QObject *, const char *)>(static_cast<void *>(parameters[0])));
        return;
    case 28:
        dynamic_cast<QcSignalRouter *>(target)->connectEventsCore(static_cast<QObject *>(parameters[0]));
        return;
    case 29:
        dynamic_cast<QcSignalRouter *>(target)->connectSignalCore(static_cast<QObject *>(parameters[0]), static_cast<char *>(static_cast<void *>(parameters[1])));
        return;
    case 30:
        *returnValue = new QcSynchronizationContext(reinterpret_cast<void (*)(void *, void *)>(static_cast<void *>(parameters[0])));
        return;
    case 31:
        dynamic_cast<QcSynchronizationContext *>(target)->postCallback(static_cast<void*>(parameters[0]), static_cast<void*>(parameters[1]));
        return;
    case 32:
        *returnValue = new QFormLayout();
        return;
    case 33:
        dynamic_cast<QFormLayout *>(target)->addRow(static_cast<QString>(parameters[0]), dynamic_cast<QLayout *>(static_cast<QObject *>(parameters[1])));
        return;
    case 34:
        dynamic_cast<QFormLayout *>(target)->addRow(static_cast<QString>(parameters[0]), dynamic_cast<QWidget *>(static_cast<QObject *>(parameters[1])));
        return;
    case 35:
        *returnValue = new QFrame();
        return;
    case 36:
        *returnValue = new QGridLayout();
        return;
    case 37:
        dynamic_cast<QGridLayout *>(target)->addLayout(dynamic_cast<QLayout *>(static_cast<QObject *>(parameters[0])), static_cast<qint32>(parameters[1]), static_cast<qint32>(parameters[2]), static_cast<qint32>(parameters[3]), static_cast<qint32>(parameters[4]), static_cast<Qt::AlignmentFlag>(static_cast<qint64>(parameters[5])));
        return;
    case 38:
        dynamic_cast<QGridLayout *>(target)->addWidget(dynamic_cast<QWidget *>(static_cast<QObject *>(parameters[0])), static_cast<qint32>(parameters[1]), static_cast<qint32>(parameters[2]), static_cast<qint32>(parameters[3]), static_cast<qint32>(parameters[4]), static_cast<Qt::AlignmentFlag>(static_cast<qint64>(parameters[5])));
        return;
    case 39:
        dynamic_cast<QGridLayout *>(target)->setColumnMinimumWidth(static_cast<qint32>(parameters[0]), static_cast<qint32>(parameters[1]));
        return;
    case 40:
        dynamic_cast<QGridLayout *>(target)->setColumnStretch(static_cast<qint32>(parameters[0]), static_cast<qint32>(parameters[1]));
        return;
    case 41:
        dynamic_cast<QGridLayout *>(target)->setRowMinimumHeight(static_cast<qint32>(parameters[0]), static_cast<qint32>(parameters[1]));
        return;
    case 42:
        dynamic_cast<QGridLayout *>(target)->setRowStretch(static_cast<qint32>(parameters[0]), static_cast<qint32>(parameters[1]));
        return;
    case 43:
        *returnValue = new QGroupBox();
        return;
    case 44:
        dynamic_cast<QGroupBox *>(target)->setTitle(static_cast<QString>(parameters[0]));
        return;
    case 45:
        *returnValue = dynamic_cast<QGroupBox *>(target)->title();
        return;
    case 46:
        *returnValue = new QHBoxLayout();
        return;
    case 47:
        *returnValue = new QLabel();
        return;
    case 48:
        dynamic_cast<QLabel *>(target)->setText(static_cast<QString>(parameters[0]));
        return;
    case 49:
        *returnValue = dynamic_cast<QLabel *>(target)->text();
        return;
    case 50:
        *returnValue = new QLineEdit();
        return;
    case 51:
        *returnValue = dynamic_cast<QLineEdit *>(target)->placeholderText();
        return;
    case 52:
        dynamic_cast<QLineEdit *>(target)->setPlaceholderText(static_cast<QString>(parameters[0]));
        return;
    case 53:
        dynamic_cast<QLineEdit *>(target)->setText(static_cast<QString>(parameters[0]));
        return;
    case 54:
        *returnValue = dynamic_cast<QLineEdit *>(target)->text();
        return;
    case 55:
        *returnValue = new QMainWindow();
        return;
    case 56:
        *returnValue = dynamic_cast<QMainWindow *>(target)->centralWidget();
        return;
    case 57:
        dynamic_cast<QMainWindow *>(target)->resize(static_cast<QSize>(parameters[0]));
        return;
    case 58:
        dynamic_cast<QMainWindow *>(target)->setCentralWidget(dynamic_cast<QWidget *>(static_cast<QObject *>(parameters[0])));
        return;
    case 59:
        dynamic_cast<QMainWindow *>(target)->setWindowTitle(static_cast<QString>(parameters[0]));
        return;
    case 60:
        *returnValue = dynamic_cast<QMainWindow *>(target)->size();
        return;
    case 61:
        *returnValue = dynamic_cast<QMainWindow *>(target)->windowTitle();
        return;
    case 62:
        *returnValue = new QPushButton();
        return;
    case 63:
        *returnValue = new QTreeView();
        return;
    case 64:
        *returnValue = dynamic_cast<QTreeView *>(target)->rootIsDecorated();
        return;
    case 65:
        dynamic_cast<QTreeView *>(target)->setRootIsDecorated(static_cast<bool>(parameters[0]));
        return;
    case 66:
        *returnValue = new QVBoxLayout();
        return;
    case 67:
        *returnValue = new QWidget();
        return;
    case 68:
        *returnValue = dynamic_cast<QWidget *>(target)->isVisible();
        return;
    case 69:
        *returnValue = dynamic_cast<QWidget *>(target)->layout();
        return;
    case 70:
        dynamic_cast<QWidget *>(target)->setLayout(dynamic_cast<QLayout *>(static_cast<QObject *>(parameters[0])));
        return;
    case 71:
        dynamic_cast<QWidget *>(target)->setVisible(static_cast<bool>(parameters[0]));
        return;
    case 72:
        dynamic_cast<QWidget *>(target)->show();
        return;
    default:
        qFatal("Unknown methodId: %s, methodId");
    }
}
