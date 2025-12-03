namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6622 = Foo of Foo6621 | Bar

[<RequireQualifiedAccess>]
module Foo6622 =
    let foo: Foo6622 = Foo6622.Foo Foo6621.foo
