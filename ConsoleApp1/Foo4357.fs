namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4357 = Foo of Foo4356 | Bar

[<RequireQualifiedAccess>]
module Foo4357 =
    let foo: Foo4357 = Foo4357.Foo Foo4356.foo
