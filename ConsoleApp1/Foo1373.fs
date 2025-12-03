namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1373 = Foo of Foo1372 | Bar

[<RequireQualifiedAccess>]
module Foo1373 =
    let foo: Foo1373 = Foo1373.Foo Foo1372.foo
