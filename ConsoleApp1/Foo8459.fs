namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8459 = Foo of Foo8458 | Bar

[<RequireQualifiedAccess>]
module Foo8459 =
    let foo: Foo8459 = Foo8459.Foo Foo8458.foo
