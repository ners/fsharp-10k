namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1845 = Foo of Foo1844 | Bar

[<RequireQualifiedAccess>]
module Foo1845 =
    let foo: Foo1845 = Foo1845.Foo Foo1844.foo
