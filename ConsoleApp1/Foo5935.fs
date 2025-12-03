namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5935 = Foo of Foo5934 | Bar

[<RequireQualifiedAccess>]
module Foo5935 =
    let foo: Foo5935 = Foo5935.Foo Foo5934.foo
