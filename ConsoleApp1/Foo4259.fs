namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4259 = Foo of Foo4258 | Bar

[<RequireQualifiedAccess>]
module Foo4259 =
    let foo: Foo4259 = Foo4259.Foo Foo4258.foo
