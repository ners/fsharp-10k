namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo664 = Foo of Foo663 | Bar

[<RequireQualifiedAccess>]
module Foo664 =
    let foo: Foo664 = Foo664.Foo Foo663.foo
