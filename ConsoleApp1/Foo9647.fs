namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9647 = Foo of Foo9646 | Bar

[<RequireQualifiedAccess>]
module Foo9647 =
    let foo: Foo9647 = Foo9647.Foo Foo9646.foo
