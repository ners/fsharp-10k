namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6692 = Foo of Foo6691 | Bar

[<RequireQualifiedAccess>]
module Foo6692 =
    let foo: Foo6692 = Foo6692.Foo Foo6691.foo
