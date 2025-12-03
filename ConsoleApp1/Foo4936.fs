namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4936 = Foo of Foo4935 | Bar

[<RequireQualifiedAccess>]
module Foo4936 =
    let foo: Foo4936 = Foo4936.Foo Foo4935.foo
