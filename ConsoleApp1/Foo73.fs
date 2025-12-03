namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo73 = Foo of Foo72 | Bar

[<RequireQualifiedAccess>]
module Foo73 =
    let foo: Foo73 = Foo73.Foo Foo72.foo
