namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6471 = Foo of Foo6470 | Bar

[<RequireQualifiedAccess>]
module Foo6471 =
    let foo: Foo6471 = Foo6471.Foo Foo6470.foo
