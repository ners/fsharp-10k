namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2978 = Foo of Foo2977 | Bar

[<RequireQualifiedAccess>]
module Foo2978 =
    let foo: Foo2978 = Foo2978.Foo Foo2977.foo
