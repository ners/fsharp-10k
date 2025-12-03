namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3354 = Foo of Foo3353 | Bar

[<RequireQualifiedAccess>]
module Foo3354 =
    let foo: Foo3354 = Foo3354.Foo Foo3353.foo
