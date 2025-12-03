namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4144 = Foo of Foo4143 | Bar

[<RequireQualifiedAccess>]
module Foo4144 =
    let foo: Foo4144 = Foo4144.Foo Foo4143.foo
