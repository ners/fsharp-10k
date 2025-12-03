namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3345 = Foo of Foo3344 | Bar

[<RequireQualifiedAccess>]
module Foo3345 =
    let foo: Foo3345 = Foo3345.Foo Foo3344.foo
