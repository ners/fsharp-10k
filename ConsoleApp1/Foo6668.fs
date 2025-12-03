namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6668 = Foo of Foo6667 | Bar

[<RequireQualifiedAccess>]
module Foo6668 =
    let foo: Foo6668 = Foo6668.Foo Foo6667.foo
