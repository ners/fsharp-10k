namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3044 = Foo of Foo3043 | Bar

[<RequireQualifiedAccess>]
module Foo3044 =
    let foo: Foo3044 = Foo3044.Foo Foo3043.foo
