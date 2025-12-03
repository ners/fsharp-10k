namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo651 = Foo of Foo650 | Bar

[<RequireQualifiedAccess>]
module Foo651 =
    let foo: Foo651 = Foo651.Foo Foo650.foo
