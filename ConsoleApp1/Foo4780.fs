namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4780 = Foo of Foo4779 | Bar

[<RequireQualifiedAccess>]
module Foo4780 =
    let foo: Foo4780 = Foo4780.Foo Foo4779.foo
