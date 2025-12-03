namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6186 = Foo of Foo6185 | Bar

[<RequireQualifiedAccess>]
module Foo6186 =
    let foo: Foo6186 = Foo6186.Foo Foo6185.foo
