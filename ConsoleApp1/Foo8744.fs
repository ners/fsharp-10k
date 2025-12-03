namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8744 = Foo of Foo8743 | Bar

[<RequireQualifiedAccess>]
module Foo8744 =
    let foo: Foo8744 = Foo8744.Foo Foo8743.foo
