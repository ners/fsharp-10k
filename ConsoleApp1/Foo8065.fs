namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8065 = Foo of Foo8064 | Bar

[<RequireQualifiedAccess>]
module Foo8065 =
    let foo: Foo8065 = Foo8065.Foo Foo8064.foo
