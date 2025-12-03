namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4294 = Foo of Foo4293 | Bar

[<RequireQualifiedAccess>]
module Foo4294 =
    let foo: Foo4294 = Foo4294.Foo Foo4293.foo
