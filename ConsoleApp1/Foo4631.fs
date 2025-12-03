namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4631 = Foo of Foo4630 | Bar

[<RequireQualifiedAccess>]
module Foo4631 =
    let foo: Foo4631 = Foo4631.Foo Foo4630.foo
