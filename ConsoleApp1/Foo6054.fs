namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6054 = Foo of Foo6053 | Bar

[<RequireQualifiedAccess>]
module Foo6054 =
    let foo: Foo6054 = Foo6054.Foo Foo6053.foo
