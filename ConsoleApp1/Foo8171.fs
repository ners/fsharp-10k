namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8171 = Foo of Foo8170 | Bar

[<RequireQualifiedAccess>]
module Foo8171 =
    let foo: Foo8171 = Foo8171.Foo Foo8170.foo
