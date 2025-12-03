namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8842 = Foo of Foo8841 | Bar

[<RequireQualifiedAccess>]
module Foo8842 =
    let foo: Foo8842 = Foo8842.Foo Foo8841.foo
