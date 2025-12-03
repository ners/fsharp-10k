namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3464 = Foo of Foo3463 | Bar

[<RequireQualifiedAccess>]
module Foo3464 =
    let foo: Foo3464 = Foo3464.Foo Foo3463.foo
