namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6515 = Foo of Foo6514 | Bar

[<RequireQualifiedAccess>]
module Foo6515 =
    let foo: Foo6515 = Foo6515.Foo Foo6514.foo
