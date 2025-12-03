namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4886 = Foo of Foo4885 | Bar

[<RequireQualifiedAccess>]
module Foo4886 =
    let foo: Foo4886 = Foo4886.Foo Foo4885.foo
