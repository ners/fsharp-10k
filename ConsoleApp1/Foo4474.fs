namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4474 = Foo of Foo4473 | Bar

[<RequireQualifiedAccess>]
module Foo4474 =
    let foo: Foo4474 = Foo4474.Foo Foo4473.foo
