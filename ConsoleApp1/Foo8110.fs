namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8110 = Foo of Foo8109 | Bar

[<RequireQualifiedAccess>]
module Foo8110 =
    let foo: Foo8110 = Foo8110.Foo Foo8109.foo
