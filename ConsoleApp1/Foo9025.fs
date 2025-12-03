namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9025 = Foo of Foo9024 | Bar

[<RequireQualifiedAccess>]
module Foo9025 =
    let foo: Foo9025 = Foo9025.Foo Foo9024.foo
