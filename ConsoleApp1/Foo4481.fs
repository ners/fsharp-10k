namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4481 = Foo of Foo4480 | Bar

[<RequireQualifiedAccess>]
module Foo4481 =
    let foo: Foo4481 = Foo4481.Foo Foo4480.foo
