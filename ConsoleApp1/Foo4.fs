namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4 = Foo of Foo3 | Bar

[<RequireQualifiedAccess>]
module Foo4 =
    let foo: Foo4 = Foo4.Foo Foo3.foo
