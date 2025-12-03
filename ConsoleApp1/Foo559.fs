namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo559 = Foo of Foo558 | Bar

[<RequireQualifiedAccess>]
module Foo559 =
    let foo: Foo559 = Foo559.Foo Foo558.foo
