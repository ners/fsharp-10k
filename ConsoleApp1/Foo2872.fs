namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2872 = Foo of Foo2871 | Bar

[<RequireQualifiedAccess>]
module Foo2872 =
    let foo: Foo2872 = Foo2872.Foo Foo2871.foo
