namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3475 = Foo of Foo3474 | Bar

[<RequireQualifiedAccess>]
module Foo3475 =
    let foo: Foo3475 = Foo3475.Foo Foo3474.foo
