#ifndef CMODELINDEX_H
#define CMODELINDEX_H

#include <QModelIndex>

struct CModelIndex
{
    qint32 Row;
    qint32 Column;
    void* InternalPointer;
    const QAbstractItemModel *Model;

    CModelIndex(QModelIndex index);
    operator QModelIndex();
};

#endif
