namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6408 = Foo of Foo6407 | Bar

[<RequireQualifiedAccess>]
module Foo6408 =
    let foo: Foo6408 = Foo6408.Foo Foo6407.foo
