namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6219 = Foo of Foo6218 | Bar

[<RequireQualifiedAccess>]
module Foo6219 =
    let foo: Foo6219 = Foo6219.Foo Foo6218.foo
