namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo878 = Foo of Foo877 | Bar

[<RequireQualifiedAccess>]
module Foo878 =
    let foo: Foo878 = Foo878.Foo Foo877.foo
