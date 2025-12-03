namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8313 = Foo of Foo8312 | Bar

[<RequireQualifiedAccess>]
module Foo8313 =
    let foo: Foo8313 = Foo8313.Foo Foo8312.foo
