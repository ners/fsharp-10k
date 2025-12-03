namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3618 = Foo of Foo3617 | Bar

[<RequireQualifiedAccess>]
module Foo3618 =
    let foo: Foo3618 = Foo3618.Foo Foo3617.foo
