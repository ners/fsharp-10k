namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9385 = Foo of Foo9384 | Bar

[<RequireQualifiedAccess>]
module Foo9385 =
    let foo: Foo9385 = Foo9385.Foo Foo9384.foo
