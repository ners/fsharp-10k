namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4295 = Foo of Foo4294 | Bar

[<RequireQualifiedAccess>]
module Foo4295 =
    let foo: Foo4295 = Foo4295.Foo Foo4294.foo
