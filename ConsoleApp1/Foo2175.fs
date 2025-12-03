namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2175 = Foo of Foo2174 | Bar

[<RequireQualifiedAccess>]
module Foo2175 =
    let foo: Foo2175 = Foo2175.Foo Foo2174.foo
