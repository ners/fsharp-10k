namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3305 = Foo of Foo3304 | Bar

[<RequireQualifiedAccess>]
module Foo3305 =
    let foo: Foo3305 = Foo3305.Foo Foo3304.foo
