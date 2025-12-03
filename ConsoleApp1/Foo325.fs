namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo325 = Foo of Foo324 | Bar

[<RequireQualifiedAccess>]
module Foo325 =
    let foo: Foo325 = Foo325.Foo Foo324.foo
