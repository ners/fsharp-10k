namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5384 = Foo of Foo5383 | Bar

[<RequireQualifiedAccess>]
module Foo5384 =
    let foo: Foo5384 = Foo5384.Foo Foo5383.foo
