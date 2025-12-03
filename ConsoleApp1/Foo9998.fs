namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9998 = Foo of Foo9997 | Bar

[<RequireQualifiedAccess>]
module Foo9998 =
    let foo: Foo9998 = Foo9998.Foo Foo9997.foo
