namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4881 = Foo of Foo4880 | Bar

[<RequireQualifiedAccess>]
module Foo4881 =
    let foo: Foo4881 = Foo4881.Foo Foo4880.foo
