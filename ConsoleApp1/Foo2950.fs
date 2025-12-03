namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2950 = Foo of Foo2949 | Bar

[<RequireQualifiedAccess>]
module Foo2950 =
    let foo: Foo2950 = Foo2950.Foo Foo2949.foo
