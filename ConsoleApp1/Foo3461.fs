namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3461 = Foo of Foo3460 | Bar

[<RequireQualifiedAccess>]
module Foo3461 =
    let foo: Foo3461 = Foo3461.Foo Foo3460.foo
