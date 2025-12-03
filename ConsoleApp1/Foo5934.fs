namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5934 = Foo of Foo5933 | Bar

[<RequireQualifiedAccess>]
module Foo5934 =
    let foo: Foo5934 = Foo5934.Foo Foo5933.foo
