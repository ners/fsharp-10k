namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3381 = Foo of Foo3380 | Bar

[<RequireQualifiedAccess>]
module Foo3381 =
    let foo: Foo3381 = Foo3381.Foo Foo3380.foo
