namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5936 = Foo of Foo5935 | Bar

[<RequireQualifiedAccess>]
module Foo5936 =
    let foo: Foo5936 = Foo5936.Foo Foo5935.foo
