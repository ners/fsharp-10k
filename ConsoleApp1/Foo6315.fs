namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6315 = Foo of Foo6314 | Bar

[<RequireQualifiedAccess>]
module Foo6315 =
    let foo: Foo6315 = Foo6315.Foo Foo6314.foo
