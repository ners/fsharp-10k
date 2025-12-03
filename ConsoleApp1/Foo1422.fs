namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1422 = Foo of Foo1421 | Bar

[<RequireQualifiedAccess>]
module Foo1422 =
    let foo: Foo1422 = Foo1422.Foo Foo1421.foo
