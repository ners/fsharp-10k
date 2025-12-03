namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9459 = Foo of Foo9458 | Bar

[<RequireQualifiedAccess>]
module Foo9459 =
    let foo: Foo9459 = Foo9459.Foo Foo9458.foo
