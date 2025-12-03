namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3096 = Foo of Foo3095 | Bar

[<RequireQualifiedAccess>]
module Foo3096 =
    let foo: Foo3096 = Foo3096.Foo Foo3095.foo
