namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3348 = Foo of Foo3347 | Bar

[<RequireQualifiedAccess>]
module Foo3348 =
    let foo: Foo3348 = Foo3348.Foo Foo3347.foo
