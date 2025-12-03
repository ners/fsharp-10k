namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5556 = Foo of Foo5555 | Bar

[<RequireQualifiedAccess>]
module Foo5556 =
    let foo: Foo5556 = Foo5556.Foo Foo5555.foo
