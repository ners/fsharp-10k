namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4948 = Foo of Foo4947 | Bar

[<RequireQualifiedAccess>]
module Foo4948 =
    let foo: Foo4948 = Foo4948.Foo Foo4947.foo
