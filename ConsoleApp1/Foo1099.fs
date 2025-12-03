namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1099 = Foo of Foo1098 | Bar

[<RequireQualifiedAccess>]
module Foo1099 =
    let foo: Foo1099 = Foo1099.Foo Foo1098.foo
