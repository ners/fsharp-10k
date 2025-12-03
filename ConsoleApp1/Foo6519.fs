namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6519 = Foo of Foo6518 | Bar

[<RequireQualifiedAccess>]
module Foo6519 =
    let foo: Foo6519 = Foo6519.Foo Foo6518.foo
