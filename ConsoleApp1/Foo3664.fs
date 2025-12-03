namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3664 = Foo of Foo3663 | Bar

[<RequireQualifiedAccess>]
module Foo3664 =
    let foo: Foo3664 = Foo3664.Foo Foo3663.foo
