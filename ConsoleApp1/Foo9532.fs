namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9532 = Foo of Foo9531 | Bar

[<RequireQualifiedAccess>]
module Foo9532 =
    let foo: Foo9532 = Foo9532.Foo Foo9531.foo
