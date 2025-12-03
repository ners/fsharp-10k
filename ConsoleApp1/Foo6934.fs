namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6934 = Foo of Foo6933 | Bar

[<RequireQualifiedAccess>]
module Foo6934 =
    let foo: Foo6934 = Foo6934.Foo Foo6933.foo
