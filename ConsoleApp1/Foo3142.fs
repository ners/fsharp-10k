namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3142 = Foo of Foo3141 | Bar

[<RequireQualifiedAccess>]
module Foo3142 =
    let foo: Foo3142 = Foo3142.Foo Foo3141.foo
