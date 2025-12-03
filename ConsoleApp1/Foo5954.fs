namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5954 = Foo of Foo5953 | Bar

[<RequireQualifiedAccess>]
module Foo5954 =
    let foo: Foo5954 = Foo5954.Foo Foo5953.foo
