namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4670 = Foo of Foo4669 | Bar

[<RequireQualifiedAccess>]
module Foo4670 =
    let foo: Foo4670 = Foo4670.Foo Foo4669.foo
