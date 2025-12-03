namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6337 = Foo of Foo6336 | Bar

[<RequireQualifiedAccess>]
module Foo6337 =
    let foo: Foo6337 = Foo6337.Foo Foo6336.foo
