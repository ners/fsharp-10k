namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4960 = Foo of Foo4959 | Bar

[<RequireQualifiedAccess>]
module Foo4960 =
    let foo: Foo4960 = Foo4960.Foo Foo4959.foo
