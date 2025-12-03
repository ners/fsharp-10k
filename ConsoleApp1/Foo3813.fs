namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3813 = Foo of Foo3812 | Bar

[<RequireQualifiedAccess>]
module Foo3813 =
    let foo: Foo3813 = Foo3813.Foo Foo3812.foo
