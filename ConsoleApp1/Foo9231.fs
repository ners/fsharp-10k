namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9231 = Foo of Foo9230 | Bar

[<RequireQualifiedAccess>]
module Foo9231 =
    let foo: Foo9231 = Foo9231.Foo Foo9230.foo
