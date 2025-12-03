namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo555 = Foo of Foo554 | Bar

[<RequireQualifiedAccess>]
module Foo555 =
    let foo: Foo555 = Foo555.Foo Foo554.foo
