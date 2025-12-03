namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9458 = Foo of Foo9457 | Bar

[<RequireQualifiedAccess>]
module Foo9458 =
    let foo: Foo9458 = Foo9458.Foo Foo9457.foo
