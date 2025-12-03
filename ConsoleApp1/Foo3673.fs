namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3673 = Foo of Foo3672 | Bar

[<RequireQualifiedAccess>]
module Foo3673 =
    let foo: Foo3673 = Foo3673.Foo Foo3672.foo
