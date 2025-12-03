namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8170 = Foo of Foo8169 | Bar

[<RequireQualifiedAccess>]
module Foo8170 =
    let foo: Foo8170 = Foo8170.Foo Foo8169.foo
