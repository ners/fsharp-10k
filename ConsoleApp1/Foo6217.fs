namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6217 = Foo of Foo6216 | Bar

[<RequireQualifiedAccess>]
module Foo6217 =
    let foo: Foo6217 = Foo6217.Foo Foo6216.foo
