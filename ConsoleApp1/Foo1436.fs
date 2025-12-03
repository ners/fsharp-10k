namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1436 = Foo of Foo1435 | Bar

[<RequireQualifiedAccess>]
module Foo1436 =
    let foo: Foo1436 = Foo1436.Foo Foo1435.foo
