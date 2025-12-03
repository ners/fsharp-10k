namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9390 = Foo of Foo9389 | Bar

[<RequireQualifiedAccess>]
module Foo9390 =
    let foo: Foo9390 = Foo9390.Foo Foo9389.foo
