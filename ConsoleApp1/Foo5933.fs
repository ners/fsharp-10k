namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5933 = Foo of Foo5932 | Bar

[<RequireQualifiedAccess>]
module Foo5933 =
    let foo: Foo5933 = Foo5933.Foo Foo5932.foo
