namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2858 = Foo of Foo2857 | Bar

[<RequireQualifiedAccess>]
module Foo2858 =
    let foo: Foo2858 = Foo2858.Foo Foo2857.foo
