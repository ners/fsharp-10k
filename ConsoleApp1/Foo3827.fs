namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3827 = Foo of Foo3826 | Bar

[<RequireQualifiedAccess>]
module Foo3827 =
    let foo: Foo3827 = Foo3827.Foo Foo3826.foo
