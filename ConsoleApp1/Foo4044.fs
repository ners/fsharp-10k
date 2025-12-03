namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4044 = Foo of Foo4043 | Bar

[<RequireQualifiedAccess>]
module Foo4044 =
    let foo: Foo4044 = Foo4044.Foo Foo4043.foo
