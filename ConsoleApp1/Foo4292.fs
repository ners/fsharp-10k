namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4292 = Foo of Foo4291 | Bar

[<RequireQualifiedAccess>]
module Foo4292 =
    let foo: Foo4292 = Foo4292.Foo Foo4291.foo
