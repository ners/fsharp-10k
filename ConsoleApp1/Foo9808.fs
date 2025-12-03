namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9808 = Foo of Foo9807 | Bar

[<RequireQualifiedAccess>]
module Foo9808 =
    let foo: Foo9808 = Foo9808.Foo Foo9807.foo
