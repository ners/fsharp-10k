namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4720 = Foo of Foo4719 | Bar

[<RequireQualifiedAccess>]
module Foo4720 =
    let foo: Foo4720 = Foo4720.Foo Foo4719.foo
