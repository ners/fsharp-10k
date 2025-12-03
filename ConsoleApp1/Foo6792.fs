namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6792 = Foo of Foo6791 | Bar

[<RequireQualifiedAccess>]
module Foo6792 =
    let foo: Foo6792 = Foo6792.Foo Foo6791.foo
