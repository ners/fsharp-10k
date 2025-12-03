namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4389 = Foo of Foo4388 | Bar

[<RequireQualifiedAccess>]
module Foo4389 =
    let foo: Foo4389 = Foo4389.Foo Foo4388.foo
