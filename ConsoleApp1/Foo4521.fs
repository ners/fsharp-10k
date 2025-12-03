namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4521 = Foo of Foo4520 | Bar

[<RequireQualifiedAccess>]
module Foo4521 =
    let foo: Foo4521 = Foo4521.Foo Foo4520.foo
