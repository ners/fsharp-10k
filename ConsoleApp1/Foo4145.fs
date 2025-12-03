namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4145 = Foo of Foo4144 | Bar

[<RequireQualifiedAccess>]
module Foo4145 =
    let foo: Foo4145 = Foo4145.Foo Foo4144.foo
