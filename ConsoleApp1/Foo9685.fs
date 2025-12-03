namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9685 = Foo of Foo9684 | Bar

[<RequireQualifiedAccess>]
module Foo9685 =
    let foo: Foo9685 = Foo9685.Foo Foo9684.foo
