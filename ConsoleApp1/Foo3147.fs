namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3147 = Foo of Foo3146 | Bar

[<RequireQualifiedAccess>]
module Foo3147 =
    let foo: Foo3147 = Foo3147.Foo Foo3146.foo
