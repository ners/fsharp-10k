namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2904 = Foo of Foo2903 | Bar

[<RequireQualifiedAccess>]
module Foo2904 =
    let foo: Foo2904 = Foo2904.Foo Foo2903.foo
