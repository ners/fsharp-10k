namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8622 = Foo of Foo8621 | Bar

[<RequireQualifiedAccess>]
module Foo8622 =
    let foo: Foo8622 = Foo8622.Foo Foo8621.foo
