namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9457 = Foo of Foo9456 | Bar

[<RequireQualifiedAccess>]
module Foo9457 =
    let foo: Foo9457 = Foo9457.Foo Foo9456.foo
