namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2977 = Foo of Foo2976 | Bar

[<RequireQualifiedAccess>]
module Foo2977 =
    let foo: Foo2977 = Foo2977.Foo Foo2976.foo
