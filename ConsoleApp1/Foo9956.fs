namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9956 = Foo of Foo9955 | Bar

[<RequireQualifiedAccess>]
module Foo9956 =
    let foo: Foo9956 = Foo9956.Foo Foo9955.foo
