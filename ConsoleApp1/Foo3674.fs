namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3674 = Foo of Foo3673 | Bar

[<RequireQualifiedAccess>]
module Foo3674 =
    let foo: Foo3674 = Foo3674.Foo Foo3673.foo
