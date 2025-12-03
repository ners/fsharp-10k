namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6727 = Foo of Foo6726 | Bar

[<RequireQualifiedAccess>]
module Foo6727 =
    let foo: Foo6727 = Foo6727.Foo Foo6726.foo
