namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1684 = Foo of Foo1683 | Bar

[<RequireQualifiedAccess>]
module Foo1684 =
    let foo: Foo1684 = Foo1684.Foo Foo1683.foo
