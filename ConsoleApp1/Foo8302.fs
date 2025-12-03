namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8302 = Foo of Foo8301 | Bar

[<RequireQualifiedAccess>]
module Foo8302 =
    let foo: Foo8302 = Foo8302.Foo Foo8301.foo
