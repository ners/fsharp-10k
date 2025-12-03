namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1725 = Foo of Foo1724 | Bar

[<RequireQualifiedAccess>]
module Foo1725 =
    let foo: Foo1725 = Foo1725.Foo Foo1724.foo
