namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3224 = Foo of Foo3223 | Bar

[<RequireQualifiedAccess>]
module Foo3224 =
    let foo: Foo3224 = Foo3224.Foo Foo3223.foo
