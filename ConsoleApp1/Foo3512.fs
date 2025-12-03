namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3512 = Foo of Foo3511 | Bar

[<RequireQualifiedAccess>]
module Foo3512 =
    let foo: Foo3512 = Foo3512.Foo Foo3511.foo
