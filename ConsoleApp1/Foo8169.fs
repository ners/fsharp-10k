namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8169 = Foo of Foo8168 | Bar

[<RequireQualifiedAccess>]
module Foo8169 =
    let foo: Foo8169 = Foo8169.Foo Foo8168.foo
