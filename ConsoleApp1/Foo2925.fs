namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2925 = Foo of Foo2924 | Bar

[<RequireQualifiedAccess>]
module Foo2925 =
    let foo: Foo2925 = Foo2925.Foo Foo2924.foo
