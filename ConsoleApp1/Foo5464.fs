namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5464 = Foo of Foo5463 | Bar

[<RequireQualifiedAccess>]
module Foo5464 =
    let foo: Foo5464 = Foo5464.Foo Foo5463.foo
