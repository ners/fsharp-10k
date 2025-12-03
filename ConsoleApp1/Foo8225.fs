namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8225 = Foo of Foo8224 | Bar

[<RequireQualifiedAccess>]
module Foo8225 =
    let foo: Foo8225 = Foo8225.Foo Foo8224.foo
