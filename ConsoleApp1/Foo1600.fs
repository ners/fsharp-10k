namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1600 = Foo of Foo1599 | Bar

[<RequireQualifiedAccess>]
module Foo1600 =
    let foo: Foo1600 = Foo1600.Foo Foo1599.foo
