namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6424 = Foo of Foo6423 | Bar

[<RequireQualifiedAccess>]
module Foo6424 =
    let foo: Foo6424 = Foo6424.Foo Foo6423.foo
