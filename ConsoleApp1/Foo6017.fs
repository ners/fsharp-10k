namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6017 = Foo of Foo6016 | Bar

[<RequireQualifiedAccess>]
module Foo6017 =
    let foo: Foo6017 = Foo6017.Foo Foo6016.foo
