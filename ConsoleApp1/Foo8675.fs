namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8675 = Foo of Foo8674 | Bar

[<RequireQualifiedAccess>]
module Foo8675 =
    let foo: Foo8675 = Foo8675.Foo Foo8674.foo
