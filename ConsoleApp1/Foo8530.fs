namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8530 = Foo of Foo8529 | Bar

[<RequireQualifiedAccess>]
module Foo8530 =
    let foo: Foo8530 = Foo8530.Foo Foo8529.foo
