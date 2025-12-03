namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1386 = Foo of Foo1385 | Bar

[<RequireQualifiedAccess>]
module Foo1386 =
    let foo: Foo1386 = Foo1386.Foo Foo1385.foo
