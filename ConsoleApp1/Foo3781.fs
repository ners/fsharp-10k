namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3781 = Foo of Foo3780 | Bar

[<RequireQualifiedAccess>]
module Foo3781 =
    let foo: Foo3781 = Foo3781.Foo Foo3780.foo
