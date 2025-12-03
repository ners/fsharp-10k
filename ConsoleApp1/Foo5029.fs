namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5029 = Foo of Foo5028 | Bar

[<RequireQualifiedAccess>]
module Foo5029 =
    let foo: Foo5029 = Foo5029.Foo Foo5028.foo
