namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3969 = Foo of Foo3968 | Bar

[<RequireQualifiedAccess>]
module Foo3969 =
    let foo: Foo3969 = Foo3969.Foo Foo3968.foo
