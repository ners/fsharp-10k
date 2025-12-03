namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5563 = Foo of Foo5562 | Bar

[<RequireQualifiedAccess>]
module Foo5563 =
    let foo: Foo5563 = Foo5563.Foo Foo5562.foo
