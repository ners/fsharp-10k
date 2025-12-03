namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6133 = Foo of Foo6132 | Bar

[<RequireQualifiedAccess>]
module Foo6133 =
    let foo: Foo6133 = Foo6133.Foo Foo6132.foo
