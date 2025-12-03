namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4669 = Foo of Foo4668 | Bar

[<RequireQualifiedAccess>]
module Foo4669 =
    let foo: Foo4669 = Foo4669.Foo Foo4668.foo
