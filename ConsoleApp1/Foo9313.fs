namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9313 = Foo of Foo9312 | Bar

[<RequireQualifiedAccess>]
module Foo9313 =
    let foo: Foo9313 = Foo9313.Foo Foo9312.foo
