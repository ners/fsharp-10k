namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8126 = Foo of Foo8125 | Bar

[<RequireQualifiedAccess>]
module Foo8126 =
    let foo: Foo8126 = Foo8126.Foo Foo8125.foo
