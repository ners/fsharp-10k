namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3223 = Foo of Foo3222 | Bar

[<RequireQualifiedAccess>]
module Foo3223 =
    let foo: Foo3223 = Foo3223.Foo Foo3222.foo
