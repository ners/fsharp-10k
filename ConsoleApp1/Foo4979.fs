namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4979 = Foo of Foo4978 | Bar

[<RequireQualifiedAccess>]
module Foo4979 =
    let foo: Foo4979 = Foo4979.Foo Foo4978.foo
