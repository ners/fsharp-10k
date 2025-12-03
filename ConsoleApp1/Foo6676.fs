namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6676 = Foo of Foo6675 | Bar

[<RequireQualifiedAccess>]
module Foo6676 =
    let foo: Foo6676 = Foo6676.Foo Foo6675.foo
