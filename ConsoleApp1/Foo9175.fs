namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9175 = Foo of Foo9174 | Bar

[<RequireQualifiedAccess>]
module Foo9175 =
    let foo: Foo9175 = Foo9175.Foo Foo9174.foo
