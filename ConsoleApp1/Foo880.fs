namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo880 = Foo of Foo879 | Bar

[<RequireQualifiedAccess>]
module Foo880 =
    let foo: Foo880 = Foo880.Foo Foo879.foo
