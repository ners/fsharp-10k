namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9024 = Foo of Foo9023 | Bar

[<RequireQualifiedAccess>]
module Foo9024 =
    let foo: Foo9024 = Foo9024.Foo Foo9023.foo
