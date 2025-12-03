namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1785 = Foo of Foo1784 | Bar

[<RequireQualifiedAccess>]
module Foo1785 =
    let foo: Foo1785 = Foo1785.Foo Foo1784.foo
