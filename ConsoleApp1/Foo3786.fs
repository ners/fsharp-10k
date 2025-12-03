namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3786 = Foo of Foo3785 | Bar

[<RequireQualifiedAccess>]
module Foo3786 =
    let foo: Foo3786 = Foo3786.Foo Foo3785.foo
