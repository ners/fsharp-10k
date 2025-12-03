namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3766 = Foo of Foo3765 | Bar

[<RequireQualifiedAccess>]
module Foo3766 =
    let foo: Foo3766 = Foo3766.Foo Foo3765.foo
