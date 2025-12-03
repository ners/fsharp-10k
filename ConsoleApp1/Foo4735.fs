namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4735 = Foo of Foo4734 | Bar

[<RequireQualifiedAccess>]
module Foo4735 =
    let foo: Foo4735 = Foo4735.Foo Foo4734.foo
