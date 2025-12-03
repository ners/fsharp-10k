namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3851 = Foo of Foo3850 | Bar

[<RequireQualifiedAccess>]
module Foo3851 =
    let foo: Foo3851 = Foo3851.Foo Foo3850.foo
