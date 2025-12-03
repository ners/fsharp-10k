namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3492 = Foo of Foo3491 | Bar

[<RequireQualifiedAccess>]
module Foo3492 =
    let foo: Foo3492 = Foo3492.Foo Foo3491.foo
