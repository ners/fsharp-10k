namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6584 = Foo of Foo6583 | Bar

[<RequireQualifiedAccess>]
module Foo6584 =
    let foo: Foo6584 = Foo6584.Foo Foo6583.foo
