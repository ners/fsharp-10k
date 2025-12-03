namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3514 = Foo of Foo3513 | Bar

[<RequireQualifiedAccess>]
module Foo3514 =
    let foo: Foo3514 = Foo3514.Foo Foo3513.foo
