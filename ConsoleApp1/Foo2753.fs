namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2753 = Foo of Foo2752 | Bar

[<RequireQualifiedAccess>]
module Foo2753 =
    let foo: Foo2753 = Foo2753.Foo Foo2752.foo
