namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6307 = Foo of Foo6306 | Bar

[<RequireQualifiedAccess>]
module Foo6307 =
    let foo: Foo6307 = Foo6307.Foo Foo6306.foo
