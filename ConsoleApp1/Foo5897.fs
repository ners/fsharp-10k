namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5897 = Foo of Foo5896 | Bar

[<RequireQualifiedAccess>]
module Foo5897 =
    let foo: Foo5897 = Foo5897.Foo Foo5896.foo
