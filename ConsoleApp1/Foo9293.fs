namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9293 = Foo of Foo9292 | Bar

[<RequireQualifiedAccess>]
module Foo9293 =
    let foo: Foo9293 = Foo9293.Foo Foo9292.foo
