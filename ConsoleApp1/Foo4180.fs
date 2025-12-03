namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4180 = Foo of Foo4179 | Bar

[<RequireQualifiedAccess>]
module Foo4180 =
    let foo: Foo4180 = Foo4180.Foo Foo4179.foo
