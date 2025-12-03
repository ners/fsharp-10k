namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4291 = Foo of Foo4290 | Bar

[<RequireQualifiedAccess>]
module Foo4291 =
    let foo: Foo4291 = Foo4291.Foo Foo4290.foo
