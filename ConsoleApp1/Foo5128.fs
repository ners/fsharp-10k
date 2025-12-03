namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5128 = Foo of Foo5127 | Bar

[<RequireQualifiedAccess>]
module Foo5128 =
    let foo: Foo5128 = Foo5128.Foo Foo5127.foo
