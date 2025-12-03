namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo326 = Foo of Foo325 | Bar

[<RequireQualifiedAccess>]
module Foo326 =
    let foo: Foo326 = Foo326.Foo Foo325.foo
