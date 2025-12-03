namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9177 = Foo of Foo9176 | Bar

[<RequireQualifiedAccess>]
module Foo9177 =
    let foo: Foo9177 = Foo9177.Foo Foo9176.foo
