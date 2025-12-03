namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1744 = Foo of Foo1743 | Bar

[<RequireQualifiedAccess>]
module Foo1744 =
    let foo: Foo1744 = Foo1744.Foo Foo1743.foo
