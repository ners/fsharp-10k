namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9645 = Foo of Foo9644 | Bar

[<RequireQualifiedAccess>]
module Foo9645 =
    let foo: Foo9645 = Foo9645.Foo Foo9644.foo
