namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8124 = Foo of Foo8123 | Bar

[<RequireQualifiedAccess>]
module Foo8124 =
    let foo: Foo8124 = Foo8124.Foo Foo8123.foo
