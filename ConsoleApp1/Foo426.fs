namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo426 = Foo of Foo425 | Bar

[<RequireQualifiedAccess>]
module Foo426 =
    let foo: Foo426 = Foo426.Foo Foo425.foo
