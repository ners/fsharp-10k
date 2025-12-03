namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo74 = Foo of Foo73 | Bar

[<RequireQualifiedAccess>]
module Foo74 =
    let foo: Foo74 = Foo74.Foo Foo73.foo
