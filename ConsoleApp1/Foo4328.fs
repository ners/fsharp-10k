namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4328 = Foo of Foo4327 | Bar

[<RequireQualifiedAccess>]
module Foo4328 =
    let foo: Foo4328 = Foo4328.Foo Foo4327.foo
