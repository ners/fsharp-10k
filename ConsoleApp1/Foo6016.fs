namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6016 = Foo of Foo6015 | Bar

[<RequireQualifiedAccess>]
module Foo6016 =
    let foo: Foo6016 = Foo6016.Foo Foo6015.foo
