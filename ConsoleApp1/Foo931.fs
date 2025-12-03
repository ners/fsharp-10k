namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo931 = Foo of Foo930 | Bar

[<RequireQualifiedAccess>]
module Foo931 =
    let foo: Foo931 = Foo931.Foo Foo930.foo
