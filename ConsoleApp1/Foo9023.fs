namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9023 = Foo of Foo9022 | Bar

[<RequireQualifiedAccess>]
module Foo9023 =
    let foo: Foo9023 = Foo9023.Foo Foo9022.foo
