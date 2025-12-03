namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo352 = Foo of Foo351 | Bar

[<RequireQualifiedAccess>]
module Foo352 =
    let foo: Foo352 = Foo352.Foo Foo351.foo
