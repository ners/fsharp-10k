namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9224 = Foo of Foo9223 | Bar

[<RequireQualifiedAccess>]
module Foo9224 =
    let foo: Foo9224 = Foo9224.Foo Foo9223.foo
