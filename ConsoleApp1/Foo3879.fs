namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3879 = Foo of Foo3878 | Bar

[<RequireQualifiedAccess>]
module Foo3879 =
    let foo: Foo3879 = Foo3879.Foo Foo3878.foo
