namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1508 = Foo of Foo1507 | Bar

[<RequireQualifiedAccess>]
module Foo1508 =
    let foo: Foo1508 = Foo1508.Foo Foo1507.foo
