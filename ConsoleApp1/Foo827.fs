namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo827 = Foo of Foo826 | Bar

[<RequireQualifiedAccess>]
module Foo827 =
    let foo: Foo827 = Foo827.Foo Foo826.foo
