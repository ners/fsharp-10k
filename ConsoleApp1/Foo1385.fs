namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1385 = Foo of Foo1384 | Bar

[<RequireQualifiedAccess>]
module Foo1385 =
    let foo: Foo1385 = Foo1385.Foo Foo1384.foo
