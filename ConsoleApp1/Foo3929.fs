namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3929 = Foo of Foo3928 | Bar

[<RequireQualifiedAccess>]
module Foo3929 =
    let foo: Foo3929 = Foo3929.Foo Foo3928.foo
