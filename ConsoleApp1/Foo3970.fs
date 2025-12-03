namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3970 = Foo of Foo3969 | Bar

[<RequireQualifiedAccess>]
module Foo3970 =
    let foo: Foo3970 = Foo3970.Foo Foo3969.foo
