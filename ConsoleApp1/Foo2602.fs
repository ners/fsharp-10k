namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2602 = Foo of Foo2601 | Bar

[<RequireQualifiedAccess>]
module Foo2602 =
    let foo: Foo2602 = Foo2602.Foo Foo2601.foo
