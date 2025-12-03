namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3166 = Foo of Foo3165 | Bar

[<RequireQualifiedAccess>]
module Foo3166 =
    let foo: Foo3166 = Foo3166.Foo Foo3165.foo
