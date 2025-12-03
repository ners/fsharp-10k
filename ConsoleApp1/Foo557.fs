namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo557 = Foo of Foo556 | Bar

[<RequireQualifiedAccess>]
module Foo557 =
    let foo: Foo557 = Foo557.Foo Foo556.foo
