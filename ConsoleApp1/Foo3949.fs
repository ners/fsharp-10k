namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3949 = Foo of Foo3948 | Bar

[<RequireQualifiedAccess>]
module Foo3949 =
    let foo: Foo3949 = Foo3949.Foo Foo3948.foo
