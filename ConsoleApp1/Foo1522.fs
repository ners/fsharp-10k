namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1522 = Foo of Foo1521 | Bar

[<RequireQualifiedAccess>]
module Foo1522 =
    let foo: Foo1522 = Foo1522.Foo Foo1521.foo
