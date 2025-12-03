namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6522 = Foo of Foo6521 | Bar

[<RequireQualifiedAccess>]
module Foo6522 =
    let foo: Foo6522 = Foo6522.Foo Foo6521.foo
