namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9646 = Foo of Foo9645 | Bar

[<RequireQualifiedAccess>]
module Foo9646 =
    let foo: Foo9646 = Foo9646.Foo Foo9645.foo
