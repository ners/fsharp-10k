namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2619 = Foo of Foo2618 | Bar

[<RequireQualifiedAccess>]
module Foo2619 =
    let foo: Foo2619 = Foo2619.Foo Foo2618.foo
