namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo236 = Foo of Foo235 | Bar

[<RequireQualifiedAccess>]
module Foo236 =
    let foo: Foo236 = Foo236.Foo Foo235.foo
