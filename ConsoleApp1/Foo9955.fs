namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9955 = Foo of Foo9954 | Bar

[<RequireQualifiedAccess>]
module Foo9955 =
    let foo: Foo9955 = Foo9955.Foo Foo9954.foo
