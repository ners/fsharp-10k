namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2273 = Foo of Foo2272 | Bar

[<RequireQualifiedAccess>]
module Foo2273 =
    let foo: Foo2273 = Foo2273.Foo Foo2272.foo
