namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo471 = Foo of Foo470 | Bar

[<RequireQualifiedAccess>]
module Foo471 =
    let foo: Foo471 = Foo471.Foo Foo470.foo
