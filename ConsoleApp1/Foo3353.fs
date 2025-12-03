namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3353 = Foo of Foo3352 | Bar

[<RequireQualifiedAccess>]
module Foo3353 =
    let foo: Foo3353 = Foo3353.Foo Foo3352.foo
