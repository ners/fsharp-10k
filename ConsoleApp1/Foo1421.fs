namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1421 = Foo of Foo1420 | Bar

[<RequireQualifiedAccess>]
module Foo1421 =
    let foo: Foo1421 = Foo1421.Foo Foo1420.foo
