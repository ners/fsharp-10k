namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6690 = Foo of Foo6689 | Bar

[<RequireQualifiedAccess>]
module Foo6690 =
    let foo: Foo6690 = Foo6690.Foo Foo6689.foo
