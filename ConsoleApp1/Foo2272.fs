namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2272 = Foo of Foo2271 | Bar

[<RequireQualifiedAccess>]
module Foo2272 =
    let foo: Foo2272 = Foo2272.Foo Foo2271.foo
