namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8287 = Foo of Foo8286 | Bar

[<RequireQualifiedAccess>]
module Foo8287 =
    let foo: Foo8287 = Foo8287.Foo Foo8286.foo
