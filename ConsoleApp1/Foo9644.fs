namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9644 = Foo of Foo9643 | Bar

[<RequireQualifiedAccess>]
module Foo9644 =
    let foo: Foo9644 = Foo9644.Foo Foo9643.foo
