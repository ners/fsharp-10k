namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo961 = Foo of Foo960 | Bar

[<RequireQualifiedAccess>]
module Foo961 =
    let foo: Foo961 = Foo961.Foo Foo960.foo
