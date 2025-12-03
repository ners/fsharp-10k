namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6175 = Foo of Foo6174 | Bar

[<RequireQualifiedAccess>]
module Foo6175 =
    let foo: Foo6175 = Foo6175.Foo Foo6174.foo
