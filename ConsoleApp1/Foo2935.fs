namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2935 = Foo of Foo2934 | Bar

[<RequireQualifiedAccess>]
module Foo2935 =
    let foo: Foo2935 = Foo2935.Foo Foo2934.foo
