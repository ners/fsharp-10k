namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8743 = Foo of Foo8742 | Bar

[<RequireQualifiedAccess>]
module Foo8743 =
    let foo: Foo8743 = Foo8743.Foo Foo8742.foo
