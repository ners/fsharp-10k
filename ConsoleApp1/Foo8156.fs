namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8156 = Foo of Foo8155 | Bar

[<RequireQualifiedAccess>]
module Foo8156 =
    let foo: Foo8156 = Foo8156.Foo Foo8155.foo
