namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2970 = Foo of Foo2969 | Bar

[<RequireQualifiedAccess>]
module Foo2970 =
    let foo: Foo2970 = Foo2970.Foo Foo2969.foo
