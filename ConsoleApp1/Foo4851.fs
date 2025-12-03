namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4851 = Foo of Foo4850 | Bar

[<RequireQualifiedAccess>]
module Foo4851 =
    let foo: Foo4851 = Foo4851.Foo Foo4850.foo
