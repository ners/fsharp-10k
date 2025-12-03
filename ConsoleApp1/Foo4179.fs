namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4179 = Foo of Foo4178 | Bar

[<RequireQualifiedAccess>]
module Foo4179 =
    let foo: Foo4179 = Foo4179.Foo Foo4178.foo
