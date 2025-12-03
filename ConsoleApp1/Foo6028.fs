namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6028 = Foo of Foo6027 | Bar

[<RequireQualifiedAccess>]
module Foo6028 =
    let foo: Foo6028 = Foo6028.Foo Foo6027.foo
