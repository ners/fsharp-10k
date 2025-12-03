namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8674 = Foo of Foo8673 | Bar

[<RequireQualifiedAccess>]
module Foo8674 =
    let foo: Foo8674 = Foo8674.Foo Foo8673.foo
