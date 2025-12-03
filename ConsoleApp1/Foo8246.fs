namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8246 = Foo of Foo8245 | Bar

[<RequireQualifiedAccess>]
module Foo8246 =
    let foo: Foo8246 = Foo8246.Foo Foo8245.foo
