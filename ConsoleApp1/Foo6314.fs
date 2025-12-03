namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6314 = Foo of Foo6313 | Bar

[<RequireQualifiedAccess>]
module Foo6314 =
    let foo: Foo6314 = Foo6314.Foo Foo6313.foo
