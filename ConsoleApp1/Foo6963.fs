namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6963 = Foo of Foo6962 | Bar

[<RequireQualifiedAccess>]
module Foo6963 =
    let foo: Foo6963 = Foo6963.Foo Foo6962.foo
