namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3882 = Foo of Foo3881 | Bar

[<RequireQualifiedAccess>]
module Foo3882 =
    let foo: Foo3882 = Foo3882.Foo Foo3881.foo
