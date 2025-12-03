namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1507 = Foo of Foo1506 | Bar

[<RequireQualifiedAccess>]
module Foo1507 =
    let foo: Foo1507 = Foo1507.Foo Foo1506.foo
