namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4826 = Foo of Foo4825 | Bar

[<RequireQualifiedAccess>]
module Foo4826 =
    let foo: Foo4826 = Foo4826.Foo Foo4825.foo
