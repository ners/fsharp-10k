namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3753 = Foo of Foo3752 | Bar

[<RequireQualifiedAccess>]
module Foo3753 =
    let foo: Foo3753 = Foo3753.Foo Foo3752.foo
