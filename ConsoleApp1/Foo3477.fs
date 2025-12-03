namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3477 = Foo of Foo3476 | Bar

[<RequireQualifiedAccess>]
module Foo3477 =
    let foo: Foo3477 = Foo3477.Foo Foo3476.foo
