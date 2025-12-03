namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4784 = Foo of Foo4783 | Bar

[<RequireQualifiedAccess>]
module Foo4784 =
    let foo: Foo4784 = Foo4784.Foo Foo4783.foo
