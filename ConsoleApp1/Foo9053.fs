namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9053 = Foo of Foo9052 | Bar

[<RequireQualifiedAccess>]
module Foo9053 =
    let foo: Foo9053 = Foo9053.Foo Foo9052.foo
