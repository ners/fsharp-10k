namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo886 = Foo of Foo885 | Bar

[<RequireQualifiedAccess>]
module Foo886 =
    let foo: Foo886 = Foo886.Foo Foo885.foo
