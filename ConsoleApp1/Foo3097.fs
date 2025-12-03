namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3097 = Foo of Foo3096 | Bar

[<RequireQualifiedAccess>]
module Foo3097 =
    let foo: Foo3097 = Foo3097.Foo Foo3096.foo
