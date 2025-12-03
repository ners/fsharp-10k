namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6404 = Foo of Foo6403 | Bar

[<RequireQualifiedAccess>]
module Foo6404 =
    let foo: Foo6404 = Foo6404.Foo Foo6403.foo
