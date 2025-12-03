namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3114 = Foo of Foo3113 | Bar

[<RequireQualifiedAccess>]
module Foo3114 =
    let foo: Foo3114 = Foo3114.Foo Foo3113.foo
