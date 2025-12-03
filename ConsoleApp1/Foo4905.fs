namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4905 = Foo of Foo4904 | Bar

[<RequireQualifiedAccess>]
module Foo4905 =
    let foo: Foo4905 = Foo4905.Foo Foo4904.foo
