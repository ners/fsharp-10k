namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9567 = Foo of Foo9566 | Bar

[<RequireQualifiedAccess>]
module Foo9567 =
    let foo: Foo9567 = Foo9567.Foo Foo9566.foo
