namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4464 = Foo of Foo4463 | Bar

[<RequireQualifiedAccess>]
module Foo4464 =
    let foo: Foo4464 = Foo4464.Foo Foo4463.foo
