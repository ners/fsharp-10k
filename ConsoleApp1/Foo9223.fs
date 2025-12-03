namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9223 = Foo of Foo9222 | Bar

[<RequireQualifiedAccess>]
module Foo9223 =
    let foo: Foo9223 = Foo9223.Foo Foo9222.foo
