namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2882 = Foo of Foo2881 | Bar

[<RequireQualifiedAccess>]
module Foo2882 =
    let foo: Foo2882 = Foo2882.Foo Foo2881.foo
