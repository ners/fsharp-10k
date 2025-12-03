namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5372 = Foo of Foo5371 | Bar

[<RequireQualifiedAccess>]
module Foo5372 =
    let foo: Foo5372 = Foo5372.Foo Foo5371.foo
