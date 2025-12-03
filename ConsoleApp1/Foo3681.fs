namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3681 = Foo of Foo3680 | Bar

[<RequireQualifiedAccess>]
module Foo3681 =
    let foo: Foo3681 = Foo3681.Foo Foo3680.foo
