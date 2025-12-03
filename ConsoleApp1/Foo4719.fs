namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4719 = Foo of Foo4718 | Bar

[<RequireQualifiedAccess>]
module Foo4719 =
    let foo: Foo4719 = Foo4719.Foo Foo4718.foo
