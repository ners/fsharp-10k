namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4887 = Foo of Foo4886 | Bar

[<RequireQualifiedAccess>]
module Foo4887 =
    let foo: Foo4887 = Foo4887.Foo Foo4886.foo
