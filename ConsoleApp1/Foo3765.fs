namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3765 = Foo of Foo3764 | Bar

[<RequireQualifiedAccess>]
module Foo3765 =
    let foo: Foo3765 = Foo3765.Foo Foo3764.foo
