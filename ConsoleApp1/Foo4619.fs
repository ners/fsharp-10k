namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4619 = Foo of Foo4618 | Bar

[<RequireQualifiedAccess>]
module Foo4619 =
    let foo: Foo4619 = Foo4619.Foo Foo4618.foo
