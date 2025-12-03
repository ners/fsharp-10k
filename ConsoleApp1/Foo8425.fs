namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8425 = Foo of Foo8424 | Bar

[<RequireQualifiedAccess>]
module Foo8425 =
    let foo: Foo8425 = Foo8425.Foo Foo8424.foo
