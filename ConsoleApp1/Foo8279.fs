namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8279 = Foo of Foo8278 | Bar

[<RequireQualifiedAccess>]
module Foo8279 =
    let foo: Foo8279 = Foo8279.Foo Foo8278.foo
