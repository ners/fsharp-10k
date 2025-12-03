namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo558 = Foo of Foo557 | Bar

[<RequireQualifiedAccess>]
module Foo558 =
    let foo: Foo558 = Foo558.Foo Foo557.foo
