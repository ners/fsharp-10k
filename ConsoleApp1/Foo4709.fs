namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4709 = Foo of Foo4708 | Bar

[<RequireQualifiedAccess>]
module Foo4709 =
    let foo: Foo4709 = Foo4709.Foo Foo4708.foo
