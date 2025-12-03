namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9531 = Foo of Foo9530 | Bar

[<RequireQualifiedAccess>]
module Foo9531 =
    let foo: Foo9531 = Foo9531.Foo Foo9530.foo
