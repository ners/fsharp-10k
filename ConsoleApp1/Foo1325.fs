namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1325 = Foo of Foo1324 | Bar

[<RequireQualifiedAccess>]
module Foo1325 =
    let foo: Foo1325 = Foo1325.Foo Foo1324.foo
