namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo939 = Foo of Foo938 | Bar

[<RequireQualifiedAccess>]
module Foo939 =
    let foo: Foo939 = Foo939.Foo Foo938.foo
