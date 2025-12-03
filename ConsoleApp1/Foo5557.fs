namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5557 = Foo of Foo5556 | Bar

[<RequireQualifiedAccess>]
module Foo5557 =
    let foo: Foo5557 = Foo5557.Foo Foo5556.foo
