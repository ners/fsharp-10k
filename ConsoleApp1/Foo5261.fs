namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5261 = Foo of Foo5260 | Bar

[<RequireQualifiedAccess>]
module Foo5261 =
    let foo: Foo5261 = Foo5261.Foo Foo5260.foo
