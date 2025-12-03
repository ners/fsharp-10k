namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3619 = Foo of Foo3618 | Bar

[<RequireQualifiedAccess>]
module Foo3619 =
    let foo: Foo3619 = Foo3619.Foo Foo3618.foo
