namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1683 = Foo of Foo1682 | Bar

[<RequireQualifiedAccess>]
module Foo1683 =
    let foo: Foo1683 = Foo1683.Foo Foo1682.foo
