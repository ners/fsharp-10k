namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8861 = Foo of Foo8860 | Bar

[<RequireQualifiedAccess>]
module Foo8861 =
    let foo: Foo8861 = Foo8861.Foo Foo8860.foo
