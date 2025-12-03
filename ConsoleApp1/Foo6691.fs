namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6691 = Foo of Foo6690 | Bar

[<RequireQualifiedAccess>]
module Foo6691 =
    let foo: Foo6691 = Foo6691.Foo Foo6690.foo
