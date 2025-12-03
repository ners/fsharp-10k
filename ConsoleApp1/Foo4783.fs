namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4783 = Foo of Foo4782 | Bar

[<RequireQualifiedAccess>]
module Foo4783 =
    let foo: Foo4783 = Foo4783.Foo Foo4782.foo
