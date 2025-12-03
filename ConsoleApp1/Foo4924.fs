namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4924 = Foo of Foo4923 | Bar

[<RequireQualifiedAccess>]
module Foo4924 =
    let foo: Foo4924 = Foo4924.Foo Foo4923.foo
