namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8113 = Foo of Foo8112 | Bar

[<RequireQualifiedAccess>]
module Foo8113 =
    let foo: Foo8113 = Foo8113.Foo Foo8112.foo
