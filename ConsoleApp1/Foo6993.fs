namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6993 = Foo of Foo6992 | Bar

[<RequireQualifiedAccess>]
module Foo6993 =
    let foo: Foo6993 = Foo6993.Foo Foo6992.foo
