namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3346 = Foo of Foo3345 | Bar

[<RequireQualifiedAccess>]
module Foo3346 =
    let foo: Foo3346 = Foo3346.Foo Foo3345.foo
