namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9822 = Foo of Foo9821 | Bar

[<RequireQualifiedAccess>]
module Foo9822 =
    let foo: Foo9822 = Foo9822.Foo Foo9821.foo
