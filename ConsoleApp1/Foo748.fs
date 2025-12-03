namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo748 = Foo of Foo747 | Bar

[<RequireQualifiedAccess>]
module Foo748 =
    let foo: Foo748 = Foo748.Foo Foo747.foo
