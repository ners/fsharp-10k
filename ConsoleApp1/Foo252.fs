namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo252 = Foo of Foo251 | Bar

[<RequireQualifiedAccess>]
module Foo252 =
    let foo: Foo252 = Foo252.Foo Foo251.foo
