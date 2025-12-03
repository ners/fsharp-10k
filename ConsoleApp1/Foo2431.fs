namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2431 = Foo of Foo2430 | Bar

[<RequireQualifiedAccess>]
module Foo2431 =
    let foo: Foo2431 = Foo2431.Foo Foo2430.foo
