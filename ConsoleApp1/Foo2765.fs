namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2765 = Foo of Foo2764 | Bar

[<RequireQualifiedAccess>]
module Foo2765 =
    let foo: Foo2765 = Foo2765.Foo Foo2764.foo
