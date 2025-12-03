namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3678 = Foo of Foo3677 | Bar

[<RequireQualifiedAccess>]
module Foo3678 =
    let foo: Foo3678 = Foo3678.Foo Foo3677.foo
