namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4986 = Foo of Foo4985 | Bar

[<RequireQualifiedAccess>]
module Foo4986 =
    let foo: Foo4986 = Foo4986.Foo Foo4985.foo
