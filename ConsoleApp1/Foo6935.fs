namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6935 = Foo of Foo6934 | Bar

[<RequireQualifiedAccess>]
module Foo6935 =
    let foo: Foo6935 = Foo6935.Foo Foo6934.foo
