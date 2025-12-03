namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6726 = Foo of Foo6725 | Bar

[<RequireQualifiedAccess>]
module Foo6726 =
    let foo: Foo6726 = Foo6726.Foo Foo6725.foo
