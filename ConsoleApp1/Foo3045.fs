namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3045 = Foo of Foo3044 | Bar

[<RequireQualifiedAccess>]
module Foo3045 =
    let foo: Foo3045 = Foo3045.Foo Foo3044.foo
