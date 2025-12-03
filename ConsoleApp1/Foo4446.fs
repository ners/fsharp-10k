namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4446 = Foo of Foo4445 | Bar

[<RequireQualifiedAccess>]
module Foo4446 =
    let foo: Foo4446 = Foo4446.Foo Foo4445.foo
