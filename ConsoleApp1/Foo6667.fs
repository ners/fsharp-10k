namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6667 = Foo of Foo6666 | Bar

[<RequireQualifiedAccess>]
module Foo6667 =
    let foo: Foo6667 = Foo6667.Foo Foo6666.foo
