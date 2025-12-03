namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8419 = Foo of Foo8418 | Bar

[<RequireQualifiedAccess>]
module Foo8419 =
    let foo: Foo8419 = Foo8419.Foo Foo8418.foo
