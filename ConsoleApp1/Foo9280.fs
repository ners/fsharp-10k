namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9280 = Foo of Foo9279 | Bar

[<RequireQualifiedAccess>]
module Foo9280 =
    let foo: Foo9280 = Foo9280.Foo Foo9279.foo
