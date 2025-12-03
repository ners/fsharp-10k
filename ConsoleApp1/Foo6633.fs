namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6633 = Foo of Foo6632 | Bar

[<RequireQualifiedAccess>]
module Foo6633 =
    let foo: Foo6633 = Foo6633.Foo Foo6632.foo
