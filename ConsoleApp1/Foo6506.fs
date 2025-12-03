namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6506 = Foo of Foo6505 | Bar

[<RequireQualifiedAccess>]
module Foo6506 =
    let foo: Foo6506 = Foo6506.Foo Foo6505.foo
