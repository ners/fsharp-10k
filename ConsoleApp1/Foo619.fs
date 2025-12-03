namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo619 = Foo of Foo618 | Bar

[<RequireQualifiedAccess>]
module Foo619 =
    let foo: Foo619 = Foo619.Foo Foo618.foo
