#include <QObject>
#include <QMetaObject>

extern "C" void QcDelete(QObject *target)
{
    delete target;
}

extern "C" QObject *QcParent(QObject *target)
{
    return target->parent();
}

extern "C" bool QcInherits(QObject *target, const char *className)
{
    return target->inherits(className);
}

extern "C" const char *QcClassName(QObject *target)
{
    return target->metaObject()->className();
}