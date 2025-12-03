namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2099 = Foo of Foo2098 | Bar

[<RequireQualifiedAccess>]
module Foo2099 =
    let foo: Foo2099 = Foo2099.Foo Foo2098.foo
