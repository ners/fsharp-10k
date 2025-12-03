namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6677 = Foo of Foo6676 | Bar

[<RequireQualifiedAccess>]
module Foo6677 =
    let foo: Foo6677 = Foo6677.Foo Foo6676.foo
