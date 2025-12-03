namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4581 = Foo of Foo4580 | Bar

[<RequireQualifiedAccess>]
module Foo4581 =
    let foo: Foo4581 = Foo4581.Foo Foo4580.foo
