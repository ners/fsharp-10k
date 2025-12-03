namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1643 = Foo of Foo1642 | Bar

[<RequireQualifiedAccess>]
module Foo1643 =
    let foo: Foo1643 = Foo1643.Foo Foo1642.foo
