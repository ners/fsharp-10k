namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2171 = Foo of Foo2170 | Bar

[<RequireQualifiedAccess>]
module Foo2171 =
    let foo: Foo2171 = Foo2171.Foo Foo2170.foo
