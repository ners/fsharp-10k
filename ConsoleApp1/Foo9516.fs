namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9516 = Foo of Foo9515 | Bar

[<RequireQualifiedAccess>]
module Foo9516 =
    let foo: Foo9516 = Foo9516.Foo Foo9515.foo
