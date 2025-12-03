namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4277 = Foo of Foo4276 | Bar

[<RequireQualifiedAccess>]
module Foo4277 =
    let foo: Foo4277 = Foo4277.Foo Foo4276.foo
