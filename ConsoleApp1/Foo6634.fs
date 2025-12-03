namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6634 = Foo of Foo6633 | Bar

[<RequireQualifiedAccess>]
module Foo6634 =
    let foo: Foo6634 = Foo6634.Foo Foo6633.foo
