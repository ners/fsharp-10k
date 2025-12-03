namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4276 = Foo of Foo4275 | Bar

[<RequireQualifiedAccess>]
module Foo4276 =
    let foo: Foo4276 = Foo4276.Foo Foo4275.foo
