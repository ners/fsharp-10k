namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3463 = Foo of Foo3462 | Bar

[<RequireQualifiedAccess>]
module Foo3463 =
    let foo: Foo3463 = Foo3463.Foo Foo3462.foo
