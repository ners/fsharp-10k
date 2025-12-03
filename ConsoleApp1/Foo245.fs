namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo245 = Foo of Foo244 | Bar

[<RequireQualifiedAccess>]
module Foo245 =
    let foo: Foo245 = Foo245.Foo Foo244.foo
