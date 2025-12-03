namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6995 = Foo of Foo6994 | Bar

[<RequireQualifiedAccess>]
module Foo6995 =
    let foo: Foo6995 = Foo6995.Foo Foo6994.foo
