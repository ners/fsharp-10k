namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8819 = Foo of Foo8818 | Bar

[<RequireQualifiedAccess>]
module Foo8819 =
    let foo: Foo8819 = Foo8819.Foo Foo8818.foo
