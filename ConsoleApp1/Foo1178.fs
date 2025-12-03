namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1178 = Foo of Foo1177 | Bar

[<RequireQualifiedAccess>]
module Foo1178 =
    let foo: Foo1178 = Foo1178.Foo Foo1177.foo
