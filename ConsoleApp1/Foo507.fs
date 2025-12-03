namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo507 = Foo of Foo506 | Bar

[<RequireQualifiedAccess>]
module Foo507 =
    let foo: Foo507 = Foo507.Foo Foo506.foo
