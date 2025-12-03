namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2752 = Foo of Foo2751 | Bar

[<RequireQualifiedAccess>]
module Foo2752 =
    let foo: Foo2752 = Foo2752.Foo Foo2751.foo
