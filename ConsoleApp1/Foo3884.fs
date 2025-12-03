namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3884 = Foo of Foo3883 | Bar

[<RequireQualifiedAccess>]
module Foo3884 =
    let foo: Foo3884 = Foo3884.Foo Foo3883.foo
