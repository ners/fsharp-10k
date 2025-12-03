namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1657 = Foo of Foo1656 | Bar

[<RequireQualifiedAccess>]
module Foo1657 =
    let foo: Foo1657 = Foo1657.Foo Foo1656.foo
