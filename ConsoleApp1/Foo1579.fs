namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1579 = Foo of Foo1578 | Bar

[<RequireQualifiedAccess>]
module Foo1579 =
    let foo: Foo1579 = Foo1579.Foo Foo1578.foo
