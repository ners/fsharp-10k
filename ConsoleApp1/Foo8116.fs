namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8116 = Foo of Foo8115 | Bar

[<RequireQualifiedAccess>]
module Foo8116 =
    let foo: Foo8116 = Foo8116.Foo Foo8115.foo
