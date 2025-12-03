namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3043 = Foo of Foo3042 | Bar

[<RequireQualifiedAccess>]
module Foo3043 =
    let foo: Foo3043 = Foo3043.Foo Foo3042.foo
