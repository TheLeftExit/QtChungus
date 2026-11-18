#include "CModelIndex.hxx"
#include <QAbstractItemModel>

struct HelperClass : public QAbstractItemModel {
    static QModelIndex createIndexPublic(const QAbstractItemModel& m, int row, int column, void* internalPointer) {
        QModelIndex (QAbstractItemModel::*foo)(int, int, const void*) const = &HelperClass::createIndex;
        return (m.*foo)(row, column, internalPointer);
    }
};

CModelIndex::CModelIndex(QModelIndex index)
{
    Row = index.row();
    Column = index.column();
    InternalPointer = index.internalPointer();
    Model = dynamic_cast<const QAbstractItemModel *>(index.model());
}

CModelIndex::operator QModelIndex()
{
    return HelperClass::createIndexPublic(*Model, Row, Column, InternalPointer);
}