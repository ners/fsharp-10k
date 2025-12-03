namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3770 = Foo of Foo3769 | Bar

[<RequireQualifiedAccess>]
module Foo3770 =
    let foo: Foo3770 = Foo3770.Foo Foo3769.foo
