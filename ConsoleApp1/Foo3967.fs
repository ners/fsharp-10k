namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3967 = Foo of Foo3966 | Bar

[<RequireQualifiedAccess>]
module Foo3967 =
    let foo: Foo3967 = Foo3967.Foo Foo3966.foo
