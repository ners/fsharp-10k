namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3112 = Foo of Foo3111 | Bar

[<RequireQualifiedAccess>]
module Foo3112 =
    let foo: Foo3112 = Foo3112.Foo Foo3111.foo
