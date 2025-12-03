namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo608 = Foo of Foo607 | Bar

[<RequireQualifiedAccess>]
module Foo608 =
    let foo: Foo608 = Foo608.Foo Foo607.foo
