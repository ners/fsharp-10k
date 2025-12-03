namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo355 = Foo of Foo354 | Bar

[<RequireQualifiedAccess>]
module Foo355 =
    let foo: Foo355 = Foo355.Foo Foo354.foo
