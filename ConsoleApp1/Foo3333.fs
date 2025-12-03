namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3333 = Foo of Foo3332 | Bar

[<RequireQualifiedAccess>]
module Foo3333 =
    let foo: Foo3333 = Foo3333.Foo Foo3332.foo
