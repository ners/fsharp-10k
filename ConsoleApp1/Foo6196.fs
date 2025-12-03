namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6196 = Foo of Foo6195 | Bar

[<RequireQualifiedAccess>]
module Foo6196 =
    let foo: Foo6196 = Foo6196.Foo Foo6195.foo
