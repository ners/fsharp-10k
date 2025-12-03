namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4827 = Foo of Foo4826 | Bar

[<RequireQualifiedAccess>]
module Foo4827 =
    let foo: Foo4827 = Foo4827.Foo Foo4826.foo
