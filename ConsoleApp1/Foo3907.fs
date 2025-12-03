namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3907 = Foo of Foo3906 | Bar

[<RequireQualifiedAccess>]
module Foo3907 =
    let foo: Foo3907 = Foo3907.Foo Foo3906.foo
