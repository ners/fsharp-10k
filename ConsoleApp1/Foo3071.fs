namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3071 = Foo of Foo3070 | Bar

[<RequireQualifiedAccess>]
module Foo3071 =
    let foo: Foo3071 = Foo3071.Foo Foo3070.foo
