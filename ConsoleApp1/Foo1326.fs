namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1326 = Foo of Foo1325 | Bar

[<RequireQualifiedAccess>]
module Foo1326 =
    let foo: Foo1326 = Foo1326.Foo Foo1325.foo
