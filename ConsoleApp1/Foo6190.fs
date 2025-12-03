namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6190 = Foo of Foo6189 | Bar

[<RequireQualifiedAccess>]
module Foo6190 =
    let foo: Foo6190 = Foo6190.Foo Foo6189.foo
