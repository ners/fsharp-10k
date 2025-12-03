namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3771 = Foo of Foo3770 | Bar

[<RequireQualifiedAccess>]
module Foo3771 =
    let foo: Foo3771 = Foo3771.Foo Foo3770.foo
