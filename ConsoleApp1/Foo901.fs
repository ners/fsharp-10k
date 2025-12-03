namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo901 = Foo of Foo900 | Bar

[<RequireQualifiedAccess>]
module Foo901 =
    let foo: Foo901 = Foo901.Foo Foo900.foo
