namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4408 = Foo of Foo4407 | Bar

[<RequireQualifiedAccess>]
module Foo4408 =
    let foo: Foo4408 = Foo4408.Foo Foo4407.foo
