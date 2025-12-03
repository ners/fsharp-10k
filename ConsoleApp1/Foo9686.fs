namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9686 = Foo of Foo9685 | Bar

[<RequireQualifiedAccess>]
module Foo9686 =
    let foo: Foo9686 = Foo9686.Foo Foo9685.foo
