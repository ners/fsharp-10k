namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5126 = Foo of Foo5125 | Bar

[<RequireQualifiedAccess>]
module Foo5126 =
    let foo: Foo5126 = Foo5126.Foo Foo5125.foo
