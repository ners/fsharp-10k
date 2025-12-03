namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8125 = Foo of Foo8124 | Bar

[<RequireQualifiedAccess>]
module Foo8125 =
    let foo: Foo8125 = Foo8125.Foo Foo8124.foo
