namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3146 = Foo of Foo3145 | Bar

[<RequireQualifiedAccess>]
module Foo3146 =
    let foo: Foo3146 = Foo3146.Foo Foo3145.foo
