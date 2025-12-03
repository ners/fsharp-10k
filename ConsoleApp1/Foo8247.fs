namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8247 = Foo of Foo8246 | Bar

[<RequireQualifiedAccess>]
module Foo8247 =
    let foo: Foo8247 = Foo8247.Foo Foo8246.foo
