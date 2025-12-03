namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2988 = Foo of Foo2987 | Bar

[<RequireQualifiedAccess>]
module Foo2988 =
    let foo: Foo2988 = Foo2988.Foo Foo2987.foo
