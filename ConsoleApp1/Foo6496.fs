namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6496 = Foo of Foo6495 | Bar

[<RequireQualifiedAccess>]
module Foo6496 =
    let foo: Foo6496 = Foo6496.Foo Foo6495.foo
