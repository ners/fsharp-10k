namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1274 = Foo of Foo1273 | Bar

[<RequireQualifiedAccess>]
module Foo1274 =
    let foo: Foo1274 = Foo1274.Foo Foo1273.foo
