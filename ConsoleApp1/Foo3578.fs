namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3578 = Foo of Foo3577 | Bar

[<RequireQualifiedAccess>]
module Foo3578 =
    let foo: Foo3578 = Foo3578.Foo Foo3577.foo
