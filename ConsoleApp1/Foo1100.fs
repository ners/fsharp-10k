namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1100 = Foo of Foo1099 | Bar

[<RequireQualifiedAccess>]
module Foo1100 =
    let foo: Foo1100 = Foo1100.Foo Foo1099.foo
