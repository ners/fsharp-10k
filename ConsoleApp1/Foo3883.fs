namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3883 = Foo of Foo3882 | Bar

[<RequireQualifiedAccess>]
module Foo3883 =
    let foo: Foo3883 = Foo3883.Foo Foo3882.foo
