namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo674 = Foo of Foo673 | Bar

[<RequireQualifiedAccess>]
module Foo674 =
    let foo: Foo674 = Foo674.Foo Foo673.foo
