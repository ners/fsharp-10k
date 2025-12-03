namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3215 = Foo of Foo3214 | Bar

[<RequireQualifiedAccess>]
module Foo3215 =
    let foo: Foo3215 = Foo3215.Foo Foo3214.foo
