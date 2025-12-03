namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9178 = Foo of Foo9177 | Bar

[<RequireQualifiedAccess>]
module Foo9178 =
    let foo: Foo9178 = Foo9178.Foo Foo9177.foo
