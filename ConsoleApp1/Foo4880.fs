namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4880 = Foo of Foo4879 | Bar

[<RequireQualifiedAccess>]
module Foo4880 =
    let foo: Foo4880 = Foo4880.Foo Foo4879.foo
