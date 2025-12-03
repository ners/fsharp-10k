namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9389 = Foo of Foo9388 | Bar

[<RequireQualifiedAccess>]
module Foo9389 =
    let foo: Foo9389 = Foo9389.Foo Foo9388.foo
