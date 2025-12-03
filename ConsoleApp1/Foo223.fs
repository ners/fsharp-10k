namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo223 = Foo of Foo222 | Bar

[<RequireQualifiedAccess>]
module Foo223 =
    let foo: Foo223 = Foo223.Foo Foo222.foo
