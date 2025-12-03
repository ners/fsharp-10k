namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8508 = Foo of Foo8507 | Bar

[<RequireQualifiedAccess>]
module Foo8508 =
    let foo: Foo8508 = Foo8508.Foo Foo8507.foo
