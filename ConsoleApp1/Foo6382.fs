namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6382 = Foo of Foo6381 | Bar

[<RequireQualifiedAccess>]
module Foo6382 =
    let foo: Foo6382 = Foo6382.Foo Foo6381.foo
