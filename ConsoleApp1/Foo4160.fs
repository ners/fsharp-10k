namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4160 = Foo of Foo4159 | Bar

[<RequireQualifiedAccess>]
module Foo4160 =
    let foo: Foo4160 = Foo4160.Foo Foo4159.foo
