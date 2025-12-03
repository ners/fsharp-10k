namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8066 = Foo of Foo8065 | Bar

[<RequireQualifiedAccess>]
module Foo8066 =
    let foo: Foo8066 = Foo8066.Foo Foo8065.foo
