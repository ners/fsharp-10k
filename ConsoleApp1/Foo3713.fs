namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3713 = Foo of Foo3712 | Bar

[<RequireQualifiedAccess>]
module Foo3713 =
    let foo: Foo3713 = Foo3713.Foo Foo3712.foo
