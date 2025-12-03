namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6203 = Foo of Foo6202 | Bar

[<RequireQualifiedAccess>]
module Foo6203 =
    let foo: Foo6203 = Foo6203.Foo Foo6202.foo
