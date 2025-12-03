namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1697 = Foo of Foo1696 | Bar

[<RequireQualifiedAccess>]
module Foo1697 =
    let foo: Foo1697 = Foo1697.Foo Foo1696.foo
