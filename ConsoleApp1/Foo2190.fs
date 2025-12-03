namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2190 = Foo of Foo2189 | Bar

[<RequireQualifiedAccess>]
module Foo2190 =
    let foo: Foo2190 = Foo2190.Foo Foo2189.foo
