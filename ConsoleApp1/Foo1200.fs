namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1200 = Foo of Foo1199 | Bar

[<RequireQualifiedAccess>]
module Foo1200 =
    let foo: Foo1200 = Foo1200.Foo Foo1199.foo
