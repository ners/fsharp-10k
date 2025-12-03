namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo470 = Foo of Foo469 | Bar

[<RequireQualifiedAccess>]
module Foo470 =
    let foo: Foo470 = Foo470.Foo Foo469.foo
