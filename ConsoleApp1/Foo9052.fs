namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9052 = Foo of Foo9051 | Bar

[<RequireQualifiedAccess>]
module Foo9052 =
    let foo: Foo9052 = Foo9052.Foo Foo9051.foo
