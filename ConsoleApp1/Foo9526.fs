namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9526 = Foo of Foo9525 | Bar

[<RequireQualifiedAccess>]
module Foo9526 =
    let foo: Foo9526 = Foo9526.Foo Foo9525.foo
