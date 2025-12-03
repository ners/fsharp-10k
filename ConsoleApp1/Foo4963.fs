namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4963 = Foo of Foo4962 | Bar

[<RequireQualifiedAccess>]
module Foo4963 =
    let foo: Foo4963 = Foo4963.Foo Foo4962.foo
