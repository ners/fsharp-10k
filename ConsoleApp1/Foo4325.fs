namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4325 = Foo of Foo4324 | Bar

[<RequireQualifiedAccess>]
module Foo4325 =
    let foo: Foo4325 = Foo4325.Foo Foo4324.foo
