namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6514 = Foo of Foo6513 | Bar

[<RequireQualifiedAccess>]
module Foo6514 =
    let foo: Foo6514 = Foo6514.Foo Foo6513.foo
