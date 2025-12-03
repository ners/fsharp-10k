namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6530 = Foo of Foo6529 | Bar

[<RequireQualifiedAccess>]
module Foo6530 =
    let foo: Foo6530 = Foo6530.Foo Foo6529.foo
