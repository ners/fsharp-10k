namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo618 = Foo of Foo617 | Bar

[<RequireQualifiedAccess>]
module Foo618 =
    let foo: Foo618 = Foo618.Foo Foo617.foo
