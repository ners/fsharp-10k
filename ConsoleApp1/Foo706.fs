namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo706 = Foo of Foo705 | Bar

[<RequireQualifiedAccess>]
module Foo706 =
    let foo: Foo706 = Foo706.Foo Foo705.foo
