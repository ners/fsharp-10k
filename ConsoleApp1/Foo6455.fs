namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6455 = Foo of Foo6454 | Bar

[<RequireQualifiedAccess>]
module Foo6455 =
    let foo: Foo6455 = Foo6455.Foo Foo6454.foo
