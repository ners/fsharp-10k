namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6559 = Foo of Foo6558 | Bar

[<RequireQualifiedAccess>]
module Foo6559 =
    let foo: Foo6559 = Foo6559.Foo Foo6558.foo
