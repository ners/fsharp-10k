namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6619 = Foo of Foo6618 | Bar

[<RequireQualifiedAccess>]
module Foo6619 =
    let foo: Foo6619 = Foo6619.Foo Foo6618.foo
