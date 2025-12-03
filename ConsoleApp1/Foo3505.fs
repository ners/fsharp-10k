namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3505 = Foo of Foo3504 | Bar

[<RequireQualifiedAccess>]
module Foo3505 =
    let foo: Foo3505 = Foo3505.Foo Foo3504.foo
