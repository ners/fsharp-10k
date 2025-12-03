namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3779 = Foo of Foo3778 | Bar

[<RequireQualifiedAccess>]
module Foo3779 =
    let foo: Foo3779 = Foo3779.Foo Foo3778.foo
