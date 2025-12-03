namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6224 = Foo of Foo6223 | Bar

[<RequireQualifiedAccess>]
module Foo6224 =
    let foo: Foo6224 = Foo6224.Foo Foo6223.foo
