namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo525 = Foo of Foo524 | Bar

[<RequireQualifiedAccess>]
module Foo525 =
    let foo: Foo525 = Foo525.Foo Foo524.foo
