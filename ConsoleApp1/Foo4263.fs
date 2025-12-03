namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4263 = Foo of Foo4262 | Bar

[<RequireQualifiedAccess>]
module Foo4263 =
    let foo: Foo4263 = Foo4263.Foo Foo4262.foo
