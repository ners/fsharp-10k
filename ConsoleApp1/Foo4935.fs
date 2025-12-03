namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4935 = Foo of Foo4934 | Bar

[<RequireQualifiedAccess>]
module Foo4935 =
    let foo: Foo4935 = Foo4935.Foo Foo4934.foo
