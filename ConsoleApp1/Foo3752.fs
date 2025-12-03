namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3752 = Foo of Foo3751 | Bar

[<RequireQualifiedAccess>]
module Foo3752 =
    let foo: Foo3752 = Foo3752.Foo Foo3751.foo
