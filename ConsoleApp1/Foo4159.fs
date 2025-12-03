namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4159 = Foo of Foo4158 | Bar

[<RequireQualifiedAccess>]
module Foo4159 =
    let foo: Foo4159 = Foo4159.Foo Foo4158.foo
