namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6625 = Foo of Foo6624 | Bar

[<RequireQualifiedAccess>]
module Foo6625 =
    let foo: Foo6625 = Foo6625.Foo Foo6624.foo
