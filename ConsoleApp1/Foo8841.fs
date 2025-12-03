namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8841 = Foo of Foo8840 | Bar

[<RequireQualifiedAccess>]
module Foo8841 =
    let foo: Foo8841 = Foo8841.Foo Foo8840.foo
