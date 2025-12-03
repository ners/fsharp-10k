namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4296 = Foo of Foo4295 | Bar

[<RequireQualifiedAccess>]
module Foo4296 =
    let foo: Foo4296 = Foo4296.Foo Foo4295.foo
