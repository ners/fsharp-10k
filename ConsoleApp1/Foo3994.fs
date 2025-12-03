namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3994 = Foo of Foo3993 | Bar

[<RequireQualifiedAccess>]
module Foo3994 =
    let foo: Foo3994 = Foo3994.Foo Foo3993.foo
