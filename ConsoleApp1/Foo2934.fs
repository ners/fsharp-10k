namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2934 = Foo of Foo2933 | Bar

[<RequireQualifiedAccess>]
module Foo2934 =
    let foo: Foo2934 = Foo2934.Foo Foo2933.foo
